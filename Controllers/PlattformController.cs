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
    public class PlattformController : Controller
    {
        private readonly AppDbContext _context;

        public PlattformController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Plattform
        public async Task<IActionResult> Index()
        {
            return View(await _context.Plattforms.ToListAsync());
        }

        // GET: Plattform/Details/5
        public async Task<IActionResult> Details(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plattform = await _context.Plattforms
                .FirstOrDefaultAsync(m => m.PlattformId == id);
            if (plattform == null)
            {
                return NotFound();
            }

            return View(plattform);
        }

        // GET: Plattform/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Plattform/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PlattformId,Name,Hersteller")] Plattform plattform)
        {
            if (ModelState.IsValid)
            {
                _context.Add(plattform);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(plattform);
        }

        // GET: Plattform/Edit/5
        public async Task<IActionResult> Edit(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plattform = await _context.Plattforms.FindAsync(id);
            if (plattform == null)
            {
                return NotFound();
            }
            return View(plattform);
        }

        // POST: Plattform/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ulong id, [Bind("PlattformId,Name,Hersteller")] Plattform plattform)
        {
            if (id != plattform.PlattformId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(plattform);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PlattformExists(plattform.PlattformId))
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
            return View(plattform);
        }

        // GET: Plattform/Delete/5
        public async Task<IActionResult> Delete(ulong? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plattform = await _context.Plattforms
                .FirstOrDefaultAsync(m => m.PlattformId == id);
            if (plattform == null)
            {
                return NotFound();
            }

            return View(plattform);
        }

        // POST: Plattform/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(ulong id)
        {
            var plattform = await _context.Plattforms.FindAsync(id);
            if (plattform != null)
            {
                _context.Plattforms.Remove(plattform);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PlattformExists(ulong id)
        {
            return _context.Plattforms.Any(e => e.PlattformId == id);
        }
    }
}
