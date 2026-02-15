using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Finanse;

namespace Pollyglot.Intranet.Controllers
{
    public class PlatnosciController : Controller
    {
        private readonly PollyglotContext _context;

        public PlatnosciController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Platnosci
        public async Task<IActionResult> Index()
        {
            var pollyglotContext = _context.Platnosc.Include(p => p.Kurs).Include(p => p.Uczen);
            return View(await pollyglotContext.ToListAsync());
        }

        // GET: Platnosci/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var platnosc = await _context.Platnosc
                .Include(p => p.Kurs)
                .Include(p => p.Uczen)
                .FirstOrDefaultAsync(m => m.PlatnoscId == id);
            if (platnosc == null)
            {
                return NotFound();
            }

            return View(platnosc);
        }

        // GET: Platnosci/Create
        public IActionResult Create()
        {
            ViewData["KursId"] = new SelectList(_context.Kurs, "KursId", "NazwaKursu");
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie");
            return View();
        }

        // POST: Platnosci/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PlatnoscId,UczenId,KursId,Okres,Kwota,DataPlatnosci,Metoda,Status,Uwagi")] Platnosc platnosc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(platnosc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["KursId"] = new SelectList(_context.Kurs, "KursId", "NazwaKursu", platnosc.KursId);
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie", platnosc.UczenId);
            return View(platnosc);
        }

        // GET: Platnosci/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var platnosc = await _context.Platnosc.FindAsync(id);
            if (platnosc == null)
            {
                return NotFound();
            }
            ViewData["KursId"] = new SelectList(_context.Kurs, "KursId", "NazwaKursu", platnosc.KursId);
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie", platnosc.UczenId);
            return View(platnosc);
        }

        // POST: Platnosci/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PlatnoscId,UczenId,KursId,Okres,Kwota,DataPlatnosci,Metoda,Status,Uwagi")] Platnosc platnosc)
        {
            if (id != platnosc.PlatnoscId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(platnosc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PlatnoscExists(platnosc.PlatnoscId))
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
            ViewData["KursId"] = new SelectList(_context.Kurs, "KursId", "NazwaKursu", platnosc.KursId);
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie", platnosc.UczenId);
            return View(platnosc);
        }

        // GET: Platnosci/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var platnosc = await _context.Platnosc
                .Include(p => p.Kurs)
                .Include(p => p.Uczen)
                .FirstOrDefaultAsync(m => m.PlatnoscId == id);
            if (platnosc == null)
            {
                return NotFound();
            }

            return View(platnosc);
        }

        // POST: Platnosci/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var platnosc = await _context.Platnosc.FindAsync(id);
            if (platnosc != null)
            {
                _context.Platnosc.Remove(platnosc);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Płatność została usunięta.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć płatności, ponieważ jest powiązana z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool PlatnoscExists(int id)
        {
            return _context.Platnosc.Any(e => e.PlatnoscId == id);
        }
    }
}
