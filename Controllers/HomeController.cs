using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Data;
using spielbacklog_Oehler_Ruben.Models;
using spielbacklog_Oehler_Ruben.Models.ViewModels;

namespace spielbacklog_Oehler_Ruben.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(AppDbContext context, ILogger<HomeController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new DashboardViewModel
            {
                GesamtSpiele     = await _context.Backlogeintrags.CountAsync(),
                Abgeschlossen    = await _context.Backlogeintrags.CountAsync(b => b.Status.Name == "Abgeschlossen"),
                AmSpielen        = await _context.Backlogeintrags.CountAsync(b => b.Status.Name == "Spielt"),
                Geplant          = await _context.Backlogeintrags.CountAsync(b => b.Status.Name == "Geplant"),
                AmSpielen_Liste = await _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Include(b => b.Status)
                    .Include(b => b.Plattform)
                    .Where(b => b.Status.Name == "Spielt")
                    .OrderByDescending(b => b.AktualisiertAm)
                    .Take(6)
                    .ToListAsync(),
                Pausiert_Liste = await _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Include(b => b.Status)
                    .Include(b => b.Plattform)
                    .Where(b => b.Status.Name == "Pausiert")
                    .OrderByDescending(b => b.AktualisiertAm)
                    .Take(6)
                    .ToListAsync(),
                Geplant_Liste = await _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Include(b => b.Status)
                    .Include(b => b.Plattform)
                    .Where(b => b.Status.Name == "Geplant")
                    .OrderByDescending(b => b.AngelegtAm)
                    .Take(6)
                    .ToListAsync()
            };

            // Top-Plattformen: in-memory gruppieren (Record-Konstruktor lässt sich nicht zu SQL übersetzen)
            var mitPlattform = await _context.Backlogeintrags
                .Include(b => b.Plattform)
                .Where(b => b.PlattformId != null)
                .ToListAsync();
            vm.TopPlattformen = mitPlattform
                .GroupBy(b => b.Plattform!.Name)
                .Select(grp => new StatEintrag(grp.Key, grp.Count()))
                .OrderByDescending(s => s.Anzahl)
                .Take(5)
                .ToList();

            // Top-Genres: über M:N (Spiel.Genres) – robust in-memory nach ToListAsync gruppieren
            var alleMitGenres = await _context.Backlogeintrags
                .Include(b => b.Spiel)
                    .ThenInclude(s => s.Genres)
                .ToListAsync();
            vm.TopGenres = alleMitGenres
                .SelectMany(b => b.Spiel.Genres)
                .GroupBy(g => g.Name)
                .Select(grp => new StatEintrag(grp.Key, grp.Count()))
                .OrderByDescending(s => s.Anzahl)
                .Take(5)
                .ToList();

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
