using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Osoby;

namespace Pollyglot.Intranet.Controllers
{
    public class LektorzyController : Controller
    {
        private readonly PollyglotContext _context;

        public LektorzyController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Lektorzy
        public async Task<IActionResult> Index()
        {
            return View(await _context.Lektor.ToListAsync());
        }

        // GET: Lektorzy/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lektor = await _context.Lektor
                .FirstOrDefaultAsync(m => m.LektorId == id);
            if (lektor == null)
            {
                return NotFound();
            }

            return View(lektor);
        }

        // GET: Lektorzy/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Lektorzy/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LektorId,Imie,Nazwisko,Email,Telefon,StawkaGodzinowa,FormaZatrudnienia,DataZatrudnienia,Aktywny")] Lektor lektor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(lektor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(lektor);
        }

        // GET: Lektorzy/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lektor = await _context.Lektor.FindAsync(id);
            if (lektor == null)
            {
                return NotFound();
            }
            return View(lektor);
        }

        // POST: Lektorzy/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("LektorId,Imie,Nazwisko,Email,Telefon,StawkaGodzinowa,FormaZatrudnienia,DataZatrudnienia,Aktywny")] Lektor lektor)
        {
            if (id != lektor.LektorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lektor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LektorExists(lektor.LektorId))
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
            return View(lektor);
        }

        // GET: Lektorzy/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var lektor = await _context.Lektor
                .FirstOrDefaultAsync(m => m.LektorId == id);
            if (lektor == null)
            {
                return NotFound();
            }

            return View(lektor);
        }

        // POST: Lektorzy/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lektor = await _context.Lektor.FindAsync(id);
            if (lektor != null)
            {
                _context.Lektor.Remove(lektor);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Lektor został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć lektora, ponieważ jest powiązany z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool LektorExists(int id)
        {
            return _context.Lektor.Any(e => e.LektorId == id);
        }
    }
}
