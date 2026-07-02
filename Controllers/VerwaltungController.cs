using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Data;
using spielbacklog_Oehler_Ruben.Models;
using spielbacklog_Oehler_Ruben.Services;

namespace spielbacklog_Oehler_Ruben.Controllers
{
    public class VerwaltungController : Controller
    {
        private readonly AppDbContext _context;
        private readonly SteamBibliothekService _steamBibliothekService;

        public VerwaltungController(AppDbContext context, SteamBibliothekService steamBibliothekService)
        {
            _context = context;
            _steamBibliothekService = steamBibliothekService;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.Plattformen = await _context.Plattforms.OrderBy(p => p.Name).ToListAsync();
            ViewBag.Stores      = await _context.Stores.OrderBy(s => s.Name).ToListAsync();
            ViewBag.Benutzer    = await _context.Benutzers.OrderBy(b => b.Benutzername).ToListAsync();
            return View();
        }

        // ── Plattform ──────────────────────────────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> PlattformHinzufuegen(string name, string? hersteller)
        {
            if (!string.IsNullOrWhiteSpace(name))
                _context.Plattforms.Add(new Plattform { Name = name.Trim(), Hersteller = hersteller?.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> PlattformLoeschen(ulong id)
        {
            var p = await _context.Plattforms.FindAsync(id);
            if (p != null) _context.Plattforms.Remove(p);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ── Store ──────────────────────────────────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> StoreHinzufuegen(string name, string? url)
        {
            if (!string.IsNullOrWhiteSpace(name))
                _context.Stores.Add(new Store { Name = name.Trim(), Url = url?.Trim() });
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> StoreLoeschen(ulong id)
        {
            var s = await _context.Stores.FindAsync(id);
            if (s != null) _context.Stores.Remove(s);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ── Benutzer ───────────────────────────────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> BenutzerHinzufuegen(string benutzername, string email)
        {
            if (!string.IsNullOrWhiteSpace(benutzername) && !string.IsNullOrWhiteSpace(email))
            {
                var name = benutzername.Trim();
                name = char.ToUpper(name[0]) + name[1..];
                _context.Benutzers.Add(new Benutzer
                {
                    Benutzername = name,
                    Email        = email.Trim(),
                    PasswortHash = "-"
                });
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> BenutzerLoeschen(ulong id)
        {
            var b = await _context.Benutzers.FindAsync(id);
            if (b != null) _context.Benutzers.Remove(b);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // ── Steam Tutorial ─────────────────────────────────────────────────────

        public IActionResult SteamTutorial() => View();

        // ── Steam-Bibliothek-Import ────────────────────────────────────────────

        [HttpPost]
        public async Task<IActionResult> SteamBibliothekImportieren(string steamId, string apiKey, ulong benutzerId)
        {
            var bibliothek = await _steamBibliothekService.LadeBibliothekAsync(steamId, apiKey);

            var vorhandeneEintraege = await _context.Backlogeintrags
                .Where(e => e.BenutzerId == benutzerId)
                .ToListAsync();

            var vorhandeneSpiele = await _context.Spiels.ToListAsync();

            var steamStore = await _context.Stores
                .FirstOrDefaultAsync(s => s.Name.ToLower().Contains("steam"));
            ulong? steamStoreId = steamStore?.StoreId;

            var grenze30 = DateTimeOffset.UtcNow.AddDays(-30).ToUnixTimeSeconds();
            var grenze80 = DateTimeOffset.UtcNow.AddDays(-80).ToUnixTimeSeconds();
            int anzahl = 0;

            foreach (var spiel in bibliothek)
            {
                var vorhandenesSpiel = vorhandeneSpiele
                    .FirstOrDefault(s => s.Titel.Equals(spiel.Name, StringComparison.OrdinalIgnoreCase));

                if (vorhandenesSpiel == null)
                {
                    vorhandenesSpiel = new Spiel
                    {
                        Titel   = spiel.Name,
                        BildUrl = $"https://cdn.akamai.steamstatic.com/steam/apps/{spiel.AppId}/header.jpg"
                    };
                    _context.Spiels.Add(vorhandenesSpiel);
                    await _context.SaveChangesAsync();
                    vorhandeneSpiele.Add(vorhandenesSpiel);
                }

                bool bereitsVorhanden = vorhandeneEintraege
                    .Any(e => e.SpielId == vorhandenesSpiel.SpielId);

                if (bereitsVorhanden)
                    continue;

                byte statusId;
                if (spiel.RtimeLastPlayed == 0)
                    statusId = 1; // Geplant
                else if (spiel.RtimeLastPlayed >= grenze30)
                    statusId = 2; // Spielt (letzte 30 Tage)
                else if (spiel.RtimeLastPlayed >= grenze80)
                    statusId = 5; // Pausiert (30–80 Tage)
                else
                    statusId = 3; // Abgeschlossen (älter als 80 Tage)

                var eintrag = new Backlogeintrag
                {
                    SpielId      = vorhandenesSpiel.SpielId,
                    BenutzerId   = benutzerId,
                    StatusId     = statusId,
                    PrioritaetId = (byte)1,
                    StoreId      = steamStoreId
                };

                _context.Backlogeintrags.Add(eintrag);
                vorhandeneEintraege.Add(eintrag);

                // Steam-Gesamtspielzeit als EINE initiale Session anlegen.
                // Über die Navigation, damit EF beide IDs (BacklogEintragId + SessionId)
                // in einem SaveChanges generiert.
                if (spiel.PlaytimeForever > 0)
                {
                    var datum = spiel.RtimeLastPlayed > 0
                        ? DateOnly.FromDateTime(DateTimeOffset.FromUnixTimeSeconds(spiel.RtimeLastPlayed).LocalDateTime)
                        : DateOnly.FromDateTime(DateTime.Today);

                    eintrag.Spielsessions.Add(new Spielsession
                    {
                        Datum          = datum,
                        MinutenGespielt = (uint)spiel.PlaytimeForever,
                        Kommentar      = "Aus Steam importiert"
                    });
                }

                anzahl++;
            }

            await _context.SaveChangesAsync();
            TempData["ImportErgebnis"] = $"{anzahl} Spiele importiert.";
            return RedirectToAction(nameof(Index));
        }

        // ── Steam-Status aktualisieren ─────────────────────────────────────────────
        [HttpPost]
        public async Task<IActionResult> SteamStatusAktualisieren(string steamId, string apiKey, ulong benutzerId)
        {
            var bibliothek = await _steamBibliothekService.LadeBibliothekAsync(steamId, apiKey);

            if (bibliothek.Count == 0)
            {
                TempData["ImportErgebnis"] = "Steam nicht erreichbar oder keine Spiele gefunden.";
                return RedirectToAction(nameof(Index));
            }

            var grenze30 = DateTimeOffset.UtcNow.AddDays(-30).ToUnixTimeSeconds();
            var grenze80 = DateTimeOffset.UtcNow.AddDays(-80).ToUnixTimeSeconds();

            var eintraege = await _context.Backlogeintrags
                .Include(e => e.Spiel)
                .Where(e => e.BenutzerId == benutzerId)
                .ToListAsync();

            int aktualisiert = 0;

            foreach (var eintrag in eintraege)
            {
                var steamSpiel = bibliothek.FirstOrDefault(s =>
                    s.Name.Equals(eintrag.Spiel.Titel, StringComparison.OrdinalIgnoreCase));

                if (steamSpiel == null) continue;

                byte neuerStatus;
                if (steamSpiel.RtimeLastPlayed == 0)
                    neuerStatus = 1; // Geplant
                else if (steamSpiel.RtimeLastPlayed >= grenze30)
                    neuerStatus = 2; // Spielt (letzte 30 Tage)
                else if (steamSpiel.RtimeLastPlayed >= grenze80)
                    neuerStatus = 5; // Pausiert (30–80 Tage)
                else
                    neuerStatus = 3; // Abgeschlossen (älter als 80 Tage)

                if (eintrag.StatusId != neuerStatus)
                {
                    eintrag.StatusId = neuerStatus;
                    aktualisiert++;
                }
            }

            await _context.SaveChangesAsync();
            TempData["ImportErgebnis"] = $"{aktualisiert} Status aktualisiert.";
            return RedirectToAction(nameof(Index));
        }
    }
}
