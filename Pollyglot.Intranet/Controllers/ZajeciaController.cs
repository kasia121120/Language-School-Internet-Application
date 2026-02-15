using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Zajecia;

namespace Pollyglot.Intranet.Controllers
{
    public class ZajeciaController : Controller
    {
        private readonly PollyglotContext _context;

        public ZajeciaController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Zajecia
        public async Task<IActionResult> Index()
        {
            var pollyglotContext = _context.Zajecia.Include(z => z.Grupa).Include(z => z.Lektor).Include(z => z.Sala).Include(z => z.Uczen);
            return View(await pollyglotContext.ToListAsync());
        }

        // GET: Zajecia/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zajecie = await _context.Zajecia
                .Include(z => z.Grupa)
                    .ThenInclude(g => g.GrupaUczen)
                        .ThenInclude(gu => gu.Uczen)
                .Include(z => z.Lektor)
                .Include(z => z.Sala)
                .Include(z => z.Uczen)
                .Include(z => z.Obecnosc)
                    .ThenInclude(o => o.Uczen)
                .Include(z => z.Ocena)
                    .ThenInclude(o => o.Uczen)
                .FirstOrDefaultAsync(m => m.ZajeciaId == id);
            if (zajecie == null)
            {
                return NotFound();
            }

            return View(zajecie);
        }

        // GET: Zajecia/Create
        public IActionResult Create()
        {
            ViewData["GrupaId"] = new SelectList(_context.Grupa, "GrupaId", "Nazwa");
            ViewData["LektorId"] = new SelectList(
                _context.Lektor.Select(l => new { l.LektorId, FullName = l.Imie + " " + l.Nazwisko }),
                "LektorId",
                "FullName");
            ViewData["SalaId"] = new SelectList(_context.Sala, "SalaId", "Nazwa");
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie");
            return View();
        }

        // POST: Zajecia/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ZajeciaId,GrupaId,LektorId,Data,GodzinaStart,GodzinaKoniec,Temat,Uwagi,UczenId,Tryb,DzienTygodnia,Status,SalaId,RodzajZajec")] Zajecie zajecie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(zajecie);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["GrupaId"] = new SelectList(_context.Grupa, "GrupaId", "Nazwa", zajecie.GrupaId);
            ViewData["LektorId"] = new SelectList(
                _context.Lektor.Select(l => new { l.LektorId, FullName = l.Imie + " " + l.Nazwisko }),
                "LektorId",
                "FullName",
                zajecie.LektorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "SalaId", "Nazwa", zajecie.SalaId);
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie", zajecie.UczenId);
            return View(zajecie);
        }

        // GET: Zajecia/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zajecie = await _context.Zajecia.FindAsync(id);
            if (zajecie == null)
            {
                return NotFound();
            }
            ViewData["GrupaId"] = new SelectList(_context.Grupa, "GrupaId", "Nazwa", zajecie.GrupaId);
            ViewData["LektorId"] = new SelectList(
                _context.Lektor.Select(l => new { l.LektorId, FullName = l.Imie + " " + l.Nazwisko }),
                "LektorId",
                "FullName",
                zajecie.LektorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "SalaId", "Nazwa", zajecie.SalaId);
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie", zajecie.UczenId);
            return View(zajecie);
        }

        // POST: Zajecia/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ZajeciaId,GrupaId,LektorId,Data,GodzinaStart,GodzinaKoniec,Temat,Uwagi,UczenId,Tryb,DzienTygodnia,Status,SalaId,RodzajZajec")] Zajecie zajecie)
        {
            if (id != zajecie.ZajeciaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(zajecie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ZajecieExists(zajecie.ZajeciaId))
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
            ViewData["GrupaId"] = new SelectList(_context.Grupa, "GrupaId", "Nazwa", zajecie.GrupaId);
            ViewData["LektorId"] = new SelectList(
                _context.Lektor.Select(l => new { l.LektorId, FullName = l.Imie + " " + l.Nazwisko }),
                "LektorId",
                "FullName",
                zajecie.LektorId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "SalaId", "Nazwa", zajecie.SalaId);
            ViewData["UczenId"] = new SelectList(_context.Uczen, "UczenId", "Imie", zajecie.UczenId);
            return View(zajecie);
        }

        // GET: Zajecia/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var zajecie = await _context.Zajecia
                .Include(z => z.Grupa)
                .Include(z => z.Lektor)
                .Include(z => z.Sala)
                .Include(z => z.Uczen)
                .FirstOrDefaultAsync(m => m.ZajeciaId == id);
            if (zajecie == null)
            {
                return NotFound();
            }

            return View(zajecie);
        }

        // POST: Zajecia/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var zajecie = await _context.Zajecia.FindAsync(id);
            if (zajecie != null)
            {
                _context.Zajecia.Remove(zajecie);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Zajęcia zostały usunięte.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć zajęć, ponieważ są powiązane z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool ZajecieExists(int id)
        {
            return _context.Zajecia.Any(e => e.ZajeciaId == id);
        }
    }
}
