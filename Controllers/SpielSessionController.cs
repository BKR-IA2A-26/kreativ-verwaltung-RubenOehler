using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Data;
using spielbacklog_Oehler_Ruben.Models;

namespace spielbacklog_Oehler_Ruben.Controllers
{
    public class SpielSessionController : Controller
    {
        private readonly AppDbContext _context;

        public SpielSessionController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SpielSession
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Spielsessions.Include(s => s.BacklogEintrag);
            return View(await appDbContext.ToListAsync());
        }

        // GET: SpielSession/Details/5
        public async Task<IActionResult> Details(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spielsession = await _context.Spielsessions
                .Include(s => s.BacklogEintrag)
                .FirstOrDefaultAsync(m => m.SessionId == id);
            if (spielsession == null)
            {
                return NotFound();
            }

            return View(spielsession);
        }

        // GET: SpielSession/Create
        public IActionResult Create(ulong? backlogEintragId)
        {
            ViewData["BacklogEintragId"] = new SelectList(
                _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Select(b => new { b.BacklogEintragId, Titel = b.Spiel.Titel })
                    .ToList(),
                "BacklogEintragId", "Titel", backlogEintragId);
            ViewData["VorausgewaehlteBacklogId"] = backlogEintragId;
            return View();
        }

        // POST: SpielSession/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SessionId,BacklogEintragId,Datum,MinutenGespielt,Kommentar")] Spielsession spielsession)
        {
            ModelState.Remove("BacklogEintrag");

            if (ModelState.IsValid)
            {
                _context.Add(spielsession);

                // Status auf "Spielt" setzen wenn aktuell noch "Geplant"
                var eintrag = await _context.Backlogeintrags.FindAsync(spielsession.BacklogEintragId);
                if (eintrag != null && eintrag.StatusId == 1)
                    eintrag.StatusId = 2;

                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Backlogeintrag", new { id = spielsession.BacklogEintragId });
            }
            ViewData["BacklogEintragId"] = new SelectList(
                _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Select(b => new { b.BacklogEintragId, Titel = b.Spiel.Titel })
                    .ToList(),
                "BacklogEintragId", "Titel", spielsession.BacklogEintragId);
            return View(spielsession);
        }

        // GET: SpielSession/Edit/5
        public async Task<IActionResult> Edit(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spielsession = await _context.Spielsessions.FindAsync(id);
            if (spielsession == null)
            {
                return NotFound();
            }
            ViewData["BacklogEintragId"] = new SelectList(
                _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Select(b => new { b.BacklogEintragId, Titel = b.Spiel.Titel })
                    .ToList(),
                "BacklogEintragId", "Titel", spielsession.BacklogEintragId);
            return View(spielsession);
        }

        // POST: SpielSession/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ulong id, [Bind("SessionId,BacklogEintragId,Datum,MinutenGespielt,Kommentar")] Spielsession spielsession)
        {
            if (id != spielsession.SessionId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(spielsession);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SpielsessionExists(spielsession.SessionId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction("Details", "Backlogeintrag", new { id = spielsession.BacklogEintragId });
            }
            ViewData["BacklogEintragId"] = new SelectList(
                _context.Backlogeintrags
                    .Include(b => b.Spiel)
                    .Select(b => new { b.BacklogEintragId, Titel = b.Spiel.Titel })
                    .ToList(),
                "BacklogEintragId", "Titel", spielsession.BacklogEintragId);
            return View(spielsession);
        }

        // GET: SpielSession/Delete/5
        public async Task<IActionResult> Delete(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spielsession = await _context.Spielsessions
                .Include(s => s.BacklogEintrag)
                .FirstOrDefaultAsync(m => m.SessionId == id);
            if (spielsession == null)
            {
                return NotFound();
            }

            return View(spielsession);
        }

        // POST: SpielSession/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(ulong id)
        {
            var spielsession = await _context.Spielsessions.FindAsync(id);
            if (spielsession != null)
            {
                _context.Spielsessions.Remove(spielsession);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SpielsessionExists(ulong id)
        {
            return _context.Spielsessions.Any(e => e.SessionId == id);
        }
    }
}
