using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EiMoto.Models;

namespace EiMoto.Controllers
{
    public class OnibusController : Controller
    {
        private readonly AppDbContext _context;

        public OnibusController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Onibus
        public async Task<IActionResult> Index()
        {
            var onibus = await _context.Onibus
                .Include(o => o.Linha)
                .ToListAsync();
            return View(onibus);
        }

        // GET: Onibus/Create
        public IActionResult Create()
        {
            ViewData["LinhaId"] = new SelectList(_context.Linha, "Id", "Nome");
            return View();
        }

        // POST: Onibus/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,PlacaOnibus,Latitude,Longitude,LinhaId")] Onibus onibus)
        {
            if (ModelState.IsValid)
            {
                _context.Add(onibus);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LinhaId"] = new SelectList(_context.Linha, "Id", "Nome", onibus.LinhaId);
            return View(onibus);
        }

        // GET: Onibus/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var onibus = await _context.Onibus.FindAsync(id);
            if (onibus == null)
            {
                return NotFound();
            }
            ViewData["LinhaId"] = new SelectList(_context.Linha, "Id", "Nome", onibus.LinhaId);
            return View(onibus);
        }

        // POST: Onibus/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PlacaOnibus,Latitude,Longitude,LinhaId")] Onibus onibus)
        {
            if (id != onibus.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(onibus);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OnibusExists(onibus.Id))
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
            ViewData["LinhaId"] = new SelectList(_context.Linha, "Id", "Nome", onibus.LinhaId);
            return View(onibus);
        }

        // GET: Onibus/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var onibus = await _context.Onibus
                .FirstOrDefaultAsync(m => m.Id == id);
            if (onibus == null)
            {
                return NotFound();
            }

            return View(onibus);
        }

        // POST: Onibus/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var onibus = await _context.Onibus.FindAsync(id);
            if (onibus != null)
            {
                _context.Onibus.Remove(onibus);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OnibusExists(int id)
        {
            return _context.Onibus.Any(e => e.Id == id);
        }
    }
}
