using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using spielbacklog_Oehler_Ruben.Data;
using spielbacklog_Oehler_Ruben.Models;
using spielbacklog_Oehler_Ruben.Models.ViewModels;

namespace spielbacklog_Oehler_Ruben.Controllers
{
    public class BacklogeintragController : Controller
    {
        private readonly AppDbContext _context;

        public BacklogeintragController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Backlogeintrag
        public async Task<IActionResult> Index(byte? statusId, byte? prioritaetId, string? suche)
        {
            var query = _context.Backlogeintrags
                .Include(b => b.Benutzer)
                .Include(b => b.Plattform)
                .Include(b => b.Prioritaet)
                .Include(b => b.Spiel)
                .Include(b => b.Status)
                .Include(b => b.Store)
                .AsQueryable();

            // Filter nach Status
            if (statusId.HasValue)
                query = query.Where(b => b.StatusId == statusId);

            // Filter nach Priorit�t
            if (prioritaetId.HasValue)
                query = query.Where(b => b.PrioritaetId == prioritaetId);

            // Suche nach Spieltitel
            if (!string.IsNullOrEmpty(suche))
                query = query.Where(b => b.Spiel.Titel.Contains(suche));

            // Dropdowns f�r Filter bef�llen
            ViewData["StatusFilter"] = new SelectList(_context.Backlogstatuses, "StatusId", "Name", statusId);
            ViewData["PrioritaetFilter"] = new SelectList(_context.Prioritaets.OrderBy(p => p.Reihenfolge), "PrioritaetId", "Name", prioritaetId);
            ViewData["AktuellerStatus"] = statusId;
            ViewData["AktuellePrioritaet"] = prioritaetId;
            ViewData["AktuelleSuche"] = suche;

            return View(await query.ToListAsync());
        }

        // GET: Backlogeintrag/Details/5
        public async Task<IActionResult> Details(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var backlogeintrag = await _context.Backlogeintrags
                .Include(b => b.Benutzer)
                .Include(b => b.Plattform)
                .Include(b => b.Prioritaet)
                .Include(b => b.Spiel).ThenInclude(s => s.Genres)
                .Include(b => b.Status)
                .Include(b => b.Store)
                .Include(b => b.Spielsessions)
                .FirstOrDefaultAsync(m => m.BacklogEintragId == id);
            if (backlogeintrag == null)
            {
                return NotFound();
            }

            ViewBag.AlleStatus = new SelectList(await _context.Backlogstatuses.ToListAsync(), "StatusId", "Name", backlogeintrag.StatusId);

            return View(backlogeintrag);
        }

        // POST: Backlogeintrag/StatusAendern/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StatusAendern(ulong id, byte statusId)
        {
            var eintrag = await _context.Backlogeintrags.FindAsync(id);
            if (eintrag == null) return NotFound();
            eintrag.StatusId = statusId;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Backlogeintrag/Create
        public IActionResult Create()
        {
            ViewData["BenutzerId"] = new SelectList(_context.Benutzers, "BenutzerId", "Benutzername");
            ViewData["PlattformId"] = new SelectList(_context.Plattforms, "PlattformId", "Name");
            ViewData["PrioritaetId"] = new SelectList(_context.Prioritaets, "PrioritaetId", "Name");
            ViewData["SpielId"] = new SelectList(_context.Spiels, "SpielId", "Titel");
            ViewData["StatusId"] = new SelectList(_context.Backlogstatuses, "StatusId", "Name");
            ViewData["StoreId"] = new SelectList(_context.Stores, "StoreId", "Name");
            return View();
        }

        // POST: Backlogeintrag/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BacklogEintragId,BenutzerId,SpielId,PlattformId,StoreId,StatusId,PrioritaetId,Bewertung,Notizen,AngelegtAm,AktualisiertAm")] Backlogeintrag backlogeintrag)
        {
            if (ModelState.IsValid)
            {
                _context.Add(backlogeintrag);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["BenutzerId"] = new SelectList(_context.Benutzers, "BenutzerId", "Benutzername", backlogeintrag.BenutzerId);
            ViewData["PlattformId"] = new SelectList(_context.Plattforms, "PlattformId", "Name", backlogeintrag.PlattformId);
            ViewData["PrioritaetId"] = new SelectList(_context.Prioritaets, "PrioritaetId", "Name", backlogeintrag.PrioritaetId);
            ViewData["SpielId"] = new SelectList(_context.Spiels, "SpielId", "Titel", backlogeintrag.SpielId);
            ViewData["StatusId"] = new SelectList(_context.Backlogstatuses, "StatusId", "Name", backlogeintrag.StatusId);
            ViewData["StoreId"] = new SelectList(_context.Stores, "StoreId", "Name", backlogeintrag.StoreId);
            return View(backlogeintrag);
        }

        // GET: Backlogeintrag/Edit/5
        public async Task<IActionResult> Edit(ulong? id)
        {
            if (id == null) return NotFound();

            var eintrag = await _context.Backlogeintrags
                .Include(b => b.Spiel)
                .FirstOrDefaultAsync(b => b.BacklogEintragId == id);

            if (eintrag == null) return NotFound();

            var vm = new BacklogeintragBearbeitenViewModel
            {
                BacklogEintragId  = eintrag.BacklogEintragId,
                SpielTitel        = eintrag.Spiel.Titel,
                SpielBildUrl      = eintrag.Spiel.BildUrl,
                SpielReleaseJahr  = eintrag.Spiel.ReleaseJahr,
                StatusId          = eintrag.StatusId,
                PlattformId       = eintrag.PlattformId,
                StoreId           = eintrag.StoreId,
                PrioritaetId      = eintrag.PrioritaetId,
                Bewertung         = eintrag.Bewertung,
                Notizen           = eintrag.Notizen
            };

            await FuelleEditDropdownsAsync(vm);
            return View(vm);
        }

        // POST: Backlogeintrag/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ulong id, BacklogeintragBearbeitenViewModel vm)
        {
            if (id != vm.BacklogEintragId) return NotFound();

            if (!ModelState.IsValid)
            {
                await FuelleEditDropdownsAsync(vm);
                return View(vm);
            }

            var eintrag = await _context.Backlogeintrags.FindAsync(id);
            if (eintrag == null) return NotFound();

            eintrag.StatusId     = vm.StatusId;
            eintrag.PlattformId  = vm.PlattformId;
            eintrag.StoreId      = vm.StoreId;
            eintrag.PrioritaetId = vm.PrioritaetId;
            eintrag.Bewertung    = vm.Bewertung;
            eintrag.Notizen      = vm.Notizen;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Backlogeintrag/Delete/5
        public async Task<IActionResult> Delete(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var backlogeintrag = await _context.Backlogeintrags
                .Include(b => b.Benutzer)
                .Include(b => b.Plattform)
                .Include(b => b.Prioritaet)
                .Include(b => b.Spiel)
                .Include(b => b.Status)
                .Include(b => b.Store)
                .FirstOrDefaultAsync(m => m.BacklogEintragId == id);
            if (backlogeintrag == null)
            {
                return NotFound();
            }

            return View(backlogeintrag);
        }

        // POST: Backlogeintrag/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(ulong id)
        {
            var backlogeintrag = await _context.Backlogeintrags.FindAsync(id);
            if (backlogeintrag != null)
            {
                var spiel = await _context.Spiels.FindAsync(backlogeintrag.SpielId);
                _context.Backlogeintrags.Remove(backlogeintrag);
                if (spiel != null)
                    _context.Spiels.Remove(spiel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BacklogeintragExists(ulong id)
        {
            return _context.Backlogeintrags.Any(e => e.BacklogEintragId == id);
        }

        private async Task FuelleEditDropdownsAsync(BacklogeintragBearbeitenViewModel vm)
        {
            ViewData["StatusId"]     = new SelectList(await _context.Backlogstatuses.ToListAsync(), "StatusId", "Name", vm.StatusId);
            ViewData["PlattformId"]  = new SelectList(await _context.Plattforms.ToListAsync(), "PlattformId", "Name", vm.PlattformId);
            ViewData["StoreId"]      = new SelectList(await _context.Stores.ToListAsync(), "StoreId", "Name", vm.StoreId);
            ViewData["PrioritaetId"] = new SelectList(await _context.Prioritaets.OrderBy(p => p.Reihenfolge).ToListAsync(), "PrioritaetId", "Name", vm.PrioritaetId);
        }
    }
}