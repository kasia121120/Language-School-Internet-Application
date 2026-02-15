using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Slowniki;

namespace Pollyglot.Intranet.Controllers
{
    public class PodrecznikiController : Controller
    {
        private readonly PollyglotContext _context;

        public PodrecznikiController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Podreczniki
        public async Task<IActionResult> Index()
        {
            var pollyglotContext = _context.Podrecznik.Include(p => p.Jezyk);
            return View(await pollyglotContext.ToListAsync());
        }

        // GET: Podreczniki/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var podrecznik = await _context.Podrecznik
                .Include(p => p.Jezyk)
                .FirstOrDefaultAsync(m => m.PodrecznikId == id);
            if (podrecznik == null)
            {
                return NotFound();
            }

            return View(podrecznik);
        }

        // GET: Podreczniki/Create
        public IActionResult Create()
        {
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod");
            return View();
        }

        // POST: Podreczniki/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PodrecznikId,JezykId,Tytul,Autor,Wydawnictwo,Poziom,RokWydania,Opis")] Podrecznik podrecznik)
        {
            if (ModelState.IsValid)
            {
                _context.Add(podrecznik);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod", podrecznik.JezykId);
            return View(podrecznik);
        }

        // GET: Podreczniki/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var podrecznik = await _context.Podrecznik.FindAsync(id);
            if (podrecznik == null)
            {
                return NotFound();
            }
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod", podrecznik.JezykId);
            return View(podrecznik);
        }

        // POST: Podreczniki/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PodrecznikId,JezykId,Tytul,Autor,Wydawnictwo,Poziom,RokWydania,Opis")] Podrecznik podrecznik)
        {
            if (id != podrecznik.PodrecznikId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(podrecznik);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PodrecznikExists(podrecznik.PodrecznikId))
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
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod", podrecznik.JezykId);
            return View(podrecznik);
        }

        // GET: Podreczniki/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var podrecznik = await _context.Podrecznik
                .Include(p => p.Jezyk)
                .FirstOrDefaultAsync(m => m.PodrecznikId == id);
            if (podrecznik == null)
            {
                return NotFound();
            }

            return View(podrecznik);
        }

        // POST: Podreczniki/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var podrecznik = await _context.Podrecznik.FindAsync(id);
            if (podrecznik != null)
            {
                _context.Podrecznik.Remove(podrecznik);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Podręcznik został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć podręcznika, ponieważ jest powiązany z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool PodrecznikExists(int id)
        {
            return _context.Podrecznik.Any(e => e.PodrecznikId == id);
        }
    }
}
