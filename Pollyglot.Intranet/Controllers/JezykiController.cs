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
    public class JezykiController : Controller
    {
        private readonly PollyglotContext _context;

        public JezykiController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Jezyki
        public async Task<IActionResult> Index()
        {
            return View(await _context.Jezyk.ToListAsync());
        }

        // GET: Jezyki/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jezyk = await _context.Jezyk
                .FirstOrDefaultAsync(m => m.JezykId == id);
            if (jezyk == null)
            {
                return NotFound();
            }

            return View(jezyk);
        }

        // GET: Jezyki/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Jezyki/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("JezykId,Kod,Nazwa,Opis")] Jezyk jezyk)
        {
            if (ModelState.IsValid)
            {
                _context.Add(jezyk);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(jezyk);
        }

        // GET: Jezyki/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jezyk = await _context.Jezyk.FindAsync(id);
            if (jezyk == null)
            {
                return NotFound();
            }
            return View(jezyk);
        }

        // POST: Jezyki/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("JezykId,Kod,Nazwa,Opis")] Jezyk jezyk)
        {
            if (id != jezyk.JezykId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(jezyk);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JezykExists(jezyk.JezykId))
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
            return View(jezyk);
        }

        // GET: Jezyki/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jezyk = await _context.Jezyk
                .FirstOrDefaultAsync(m => m.JezykId == id);
            if (jezyk == null)
            {
                return NotFound();
            }

            return View(jezyk);
        }

        // POST: Jezyki/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var jezyk = await _context.Jezyk.FindAsync(id);
            if (jezyk != null)
            {
                _context.Jezyk.Remove(jezyk);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Język został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć języka, ponieważ jest powiązany z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool JezykExists(int id)
        {
            return _context.Jezyk.Any(e => e.JezykId == id);
        }
    }
}
