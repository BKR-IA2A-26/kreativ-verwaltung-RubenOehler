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

            // Filter nach Priorität
            if (prioritaetId.HasValue)
                query = query.Where(b => b.PrioritaetId == prioritaetId);

            // Suche nach Spieltitel
            if (!string.IsNullOrEmpty(suche))
                query = query.Where(b => b.Spiel.Titel.Contains(suche));

            // Dropdowns für Filter befüllen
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
            if (id == null)
            {
                return NotFound();
            }

            var backlogeintrag = await _context.Backlogeintrags.FindAsync(id);
            if (backlogeintrag == null)
            {
                return NotFound();
            }
            ViewData["BenutzerId"] = new SelectList(_context.Benutzers, "BenutzerId", "Benutzername", backlogeintrag.BenutzerId);
            ViewData["PlattformId"] = new SelectList(_context.Plattforms, "PlattformId", "Name", backlogeintrag.PlattformId);
            ViewData["PrioritaetId"] = new SelectList(_context.Prioritaets, "PrioritaetId", "Name", backlogeintrag.PrioritaetId);
            ViewData["SpielId"] = new SelectList(_context.Spiels, "SpielId", "Titel", backlogeintrag.SpielId);
            ViewData["StatusId"] = new SelectList(_context.Backlogstatuses, "StatusId", "Name", backlogeintrag.StatusId);
            ViewData["StoreId"] = new SelectList(_context.Stores, "StoreId", "Name", backlogeintrag.StoreId);
            return View(backlogeintrag);
        }

        // POST: Backlogeintrag/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ulong id, [Bind("BacklogEintragId,BenutzerId,SpielId,PlattformId,StoreId,StatusId,PrioritaetId,Bewertung,Notizen,AngelegtAm,AktualisiertAm")] Backlogeintrag backlogeintrag)
        {
            if (id != backlogeintrag.BacklogEintragId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(backlogeintrag);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BacklogeintragExists(backlogeintrag.BacklogEintragId))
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
            ViewData["BenutzerId"] = new SelectList(_context.Benutzers, "BenutzerId", "Benutzername", backlogeintrag.BenutzerId);
            ViewData["PlattformId"] = new SelectList(_context.Plattforms, "PlattformId", "Name", backlogeintrag.PlattformId);
            ViewData["PrioritaetId"] = new SelectList(_context.Prioritaets, "PrioritaetId", "Name", backlogeintrag.PrioritaetId);
            ViewData["SpielId"] = new SelectList(_context.Spiels, "SpielId", "Titel", backlogeintrag.SpielId);
            ViewData["StatusId"] = new SelectList(_context.Backlogstatuses, "StatusId", "Name", backlogeintrag.StatusId);
            ViewData["StoreId"] = new SelectList(_context.Stores, "StoreId", "Name", backlogeintrag.StoreId);
            return View(backlogeintrag);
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
                _context.Backlogeintrags.Remove(backlogeintrag);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BacklogeintragExists(ulong id)
        {
            return _context.Backlogeintrags.Any(e => e.BacklogEintragId == id);
        }
    }
}