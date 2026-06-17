using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Data;
using spielbacklog_Oehler_Ruben.Models;
using spielbacklog_Oehler_Ruben.Services;
using spielbacklog_Oehler_Ruben.Models.ViewModels;

namespace spielbacklog_Oehler_Ruben.Controllers
{
    public class SpielController : Controller
    {
        private readonly AppDbContext _context;
        private readonly SteamImportService _steamImportService;

        public SpielController(AppDbContext context, SteamImportService steamImportService)
        {
            _context = context;
            _steamImportService = steamImportService;
        }

        // GET: Spiel/SteamLaden?url=https://store.steampowered.com/app/570
        [HttpGet]
        public async Task<IActionResult> SteamLaden(string url)
        {
            var steamDaten = await _steamImportService.LadeSpieldatenAsync(url);

            if (steamDaten == null)
                return Json(new { success = false, fehler = "Spiel nicht gefunden oder Steam nicht erreichbar." });

            return Json(new { success = true, daten = steamDaten });
        }

        // GET: Spiel/Auswahlseite
        public IActionResult Auswahlseite()
        {
            return View();
        }

        // GET: Spiel/Hinzufuegen?modus=steam  oder  ?modus=manuell
        public async Task<IActionResult> Hinzufuegen(string modus = "manuell")
        {
            var vm = new SpielHinzufuegenViewModel { Modus = modus };
            await FuelleDropdownsAsync(vm);
            return View(vm);
        }

        // POST: Spiel/Hinzufuegen
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Hinzufuegen(SpielHinzufuegenViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await FuelleDropdownsAsync(vm);
                return View(vm);
            }

            // 1. Spiel anlegen
            string[] erlaubteModis = ["Singleplayer", "Multiplayer", "Koop"];
            var spiel = new Spiel
            {
                Titel        = vm.Titel,
                Beschreibung = vm.Beschreibung,
                BildUrl      = vm.BildUrl,
                ReleaseJahr  = vm.ReleaseJahr,
                Spielmodus   = erlaubteModis.Contains(vm.Spielmodus) ? vm.Spielmodus : null
            };

            // 2. Genres verknüpfen (fehlende automatisch anlegen)
            foreach (var genreName in vm.Genres.Where(g => !string.IsNullOrWhiteSpace(g)))
            {
                var genre = await _context.Genres
                    .FirstOrDefaultAsync(g => g.Name == genreName.Trim())
                    ?? new Genre { Name = genreName.Trim() };

                if (genre.GenreId == 0)
                    _context.Genres.Add(genre);

                spiel.Genres.Add(genre);
            }

            _context.Spiels.Add(spiel);
            await _context.SaveChangesAsync();

            // 3. Backlogeintrag anlegen
            var eintrag = new Backlogeintrag
            {
                SpielId      = spiel.SpielId,
                BenutzerId   = vm.BenutzerId,
                PlattformId  = vm.PlattformId,
                StoreId      = vm.StoreId,
                StatusId     = vm.StatusId,
                PrioritaetId = vm.PrioritaetId,
                Bewertung    = vm.Bewertung,
                Notizen      = vm.Notizen
            };

            _context.Backlogeintrags.Add(eintrag);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Backlogeintrag");
        }

        private async Task FuelleDropdownsAsync(SpielHinzufuegenViewModel vm)
        {
            ViewBag.BenutzerId   = new SelectList(await _context.Benutzers.ToListAsync(),  "BenutzerId",  "Benutzername", vm.BenutzerId);
            ViewBag.PlattformId  = new SelectList(await _context.Plattforms.ToListAsync(), "PlattformId", "Name",         vm.PlattformId);
            ViewBag.StoreId      = new SelectList(await _context.Stores.ToListAsync(),     "StoreId",     "Name",         vm.StoreId);
            ViewBag.StatusId     = new SelectList(await _context.Backlogstatuses.ToListAsync(), "StatusId", "Name",       vm.StatusId);
            ViewBag.PrioritaetId = new SelectList(await _context.Prioritaets.OrderBy(p => p.Reihenfolge).ToListAsync(), "PrioritaetId", "Name", vm.PrioritaetId);
        }

        // GET: Spiel
        public async Task<IActionResult> Index()
        {
            return View(await _context.Spiels.ToListAsync());
        }

        // GET: Spiel/Details/5
        public async Task<IActionResult> Details(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spiel = await _context.Spiels
                .FirstOrDefaultAsync(m => m.SpielId == id);
            if (spiel == null)
            {
                return NotFound();
            }

            return View(spiel);
        }

        // GET: Spiel/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Spiel/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SpielId,Titel,Beschreibung,ReleaseJahr,Spielmodus")] Spiel spiel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(spiel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(spiel);
        }

        // GET: Spiel/Edit/5
        public async Task<IActionResult> Edit(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spiel = await _context.Spiels.FindAsync(id);
            if (spiel == null)
            {
                return NotFound();
            }
            return View(spiel);
        }

        // POST: Spiel/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ulong id, [Bind("SpielId,Titel,Beschreibung,ReleaseJahr,Spielmodus")] Spiel spiel)
        {
            if (id != spiel.SpielId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(spiel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SpielExists(spiel.SpielId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(spiel);
        }

        // GET: Spiel/Delete/5
        public async Task<IActionResult> Delete(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spiel = await _context.Spiels
                .FirstOrDefaultAsync(m => m.SpielId == id);
            if (spiel == null)
            {
                return NotFound();
            }

            return View(spiel);
        }

        // POST: Spiel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(ulong id)
        {
            var spiel = await _context.Spiels.FindAsync(id);
            if (spiel != null)
            {
                _context.Spiels.Remove(spiel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SpielExists(ulong id)
        {
            return _context.Spiels.Any(e => e.SpielId == id);
        }
    }
}
