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
    public class SpielController : Controller
    {
        private readonly AppDbContext _context;

        public SpielController(AppDbContext context)
        {
            _context = context;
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
