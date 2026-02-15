using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Organizacja;

namespace Pollyglot.Intranet.Controllers
{
    public class KursyController : Controller
    {
        private readonly PollyglotContext _context;

        public KursyController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Kursy
        public async Task<IActionResult> Index()
        {
            var pollyglotContext = _context.Kurs.Include(k => k.Jezyk).Include(k => k.RodzajKursu);
            return View(await pollyglotContext.ToListAsync());
        }

        // GET: Kursy/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kurs = await _context.Kurs
                .Include(k => k.Jezyk)
                .Include(k => k.RodzajKursu)
                .FirstOrDefaultAsync(m => m.KursId == id);
            if (kurs == null)
            {
                return NotFound();
            }

            return View(kurs);
        }

        // GET: Kursy/Create
        public IActionResult Create()
        {
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod");
            ViewData["RodzajKursuId"] = new SelectList(_context.RodzajKursu, "RodzajKursuId", "Nazwa");
            return View();
        }

        // POST: Kursy/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("KursId,JezykId,RodzajKursuId,NazwaKursu,Poziom,CenaMiesieczna,Tryb")] Kurs kurs)
        {
            if (ModelState.IsValid)
            {
                _context.Add(kurs);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod", kurs.JezykId);
            ViewData["RodzajKursuId"] = new SelectList(_context.RodzajKursu, "RodzajKursuId", "Nazwa", kurs.RodzajKursuId);
            return View(kurs);
        }

        // GET: Kursy/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kurs = await _context.Kurs.FindAsync(id);
            if (kurs == null)
            {
                return NotFound();
            }
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod", kurs.JezykId);
            ViewData["RodzajKursuId"] = new SelectList(_context.RodzajKursu, "RodzajKursuId", "Nazwa", kurs.RodzajKursuId);
            return View(kurs);
        }

        // POST: Kursy/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("KursId,JezykId,RodzajKursuId,NazwaKursu,Poziom,CenaMiesieczna,Tryb")] Kurs kurs)
        {
            if (id != kurs.KursId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(kurs);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KursExists(kurs.KursId))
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
            ViewData["JezykId"] = new SelectList(_context.Jezyk, "JezykId", "Kod", kurs.JezykId);
            ViewData["RodzajKursuId"] = new SelectList(_context.RodzajKursu, "RodzajKursuId", "Nazwa", kurs.RodzajKursuId);
            return View(kurs);
        }

        // GET: Kursy/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kurs = await _context.Kurs
                .Include(k => k.Jezyk)
                .Include(k => k.RodzajKursu)
                .FirstOrDefaultAsync(m => m.KursId == id);
            if (kurs == null)
            {
                return NotFound();
            }

            return View(kurs);
        }

        // POST: Kursy/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kurs = await _context.Kurs.FindAsync(id);
            if (kurs != null)
            {
                _context.Kurs.Remove(kurs);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Kurs został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć kursu, ponieważ jest powiązany z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool KursExists(int id)
        {
            return _context.Kurs.Any(e => e.KursId == id);
        }
    }
}
