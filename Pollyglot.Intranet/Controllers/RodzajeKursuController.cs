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
    public class RodzajeKursuController : Controller
    {
        private readonly PollyglotContext _context;

        public RodzajeKursuController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: RodzajeKursu
        public async Task<IActionResult> Index()
        {
            return View(await _context.RodzajKursu.ToListAsync());
        }

        // GET: RodzajeKursu/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rodzajKursu = await _context.RodzajKursu
                .FirstOrDefaultAsync(m => m.RodzajKursuId == id);
            if (rodzajKursu == null)
            {
                return NotFound();
            }

            return View(rodzajKursu);
        }

        // GET: RodzajeKursu/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RodzajeKursu/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RodzajKursuId,Nazwa,Opis")] RodzajKursu rodzajKursu)
        {
            if (ModelState.IsValid)
            {
                _context.Add(rodzajKursu);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(rodzajKursu);
        }

        // GET: RodzajeKursu/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rodzajKursu = await _context.RodzajKursu.FindAsync(id);
            if (rodzajKursu == null)
            {
                return NotFound();
            }
            return View(rodzajKursu);
        }

        // POST: RodzajeKursu/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("RodzajKursuId,Nazwa,Opis")] RodzajKursu rodzajKursu)
        {
            if (id != rodzajKursu.RodzajKursuId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(rodzajKursu);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RodzajKursuExists(rodzajKursu.RodzajKursuId))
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
            return View(rodzajKursu);
        }

        // GET: RodzajeKursu/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var rodzajKursu = await _context.RodzajKursu
                .FirstOrDefaultAsync(m => m.RodzajKursuId == id);
            if (rodzajKursu == null)
            {
                return NotFound();
            }

            return View(rodzajKursu);
        }

        // POST: RodzajeKursu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rodzajKursu = await _context.RodzajKursu.FindAsync(id);
            if (rodzajKursu != null)
            {
                _context.RodzajKursu.Remove(rodzajKursu);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Rodzaj kursu został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć rodzaju kursu, ponieważ jest powiązany z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool RodzajKursuExists(int id)
        {
            return _context.RodzajKursu.Any(e => e.RodzajKursuId == id);
        }
    }
}
