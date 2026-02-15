using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Relacje;

namespace Pollyglot.Intranet.Controllers
{
    public class UczenKursyController : Controller
    {
        private readonly PollyglotContext _context;

        public UczenKursyController(PollyglotContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var query = _context.UczenKurs
                .Include(u => u.Uczen)
                .Include(u => u.Kurs)
                .Include(u => u.Jezyk)
                .Include(u => u.RodzajKursu)
                .Include(u => u.Lektor)
                .Include(u => u.Podrecznik)
                .AsNoTracking();

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uczenKurs = await _context.UczenKurs
                .Include(u => u.Uczen)
                .Include(u => u.Kurs)
                .Include(u => u.Jezyk)
                .Include(u => u.RodzajKursu)
                .Include(u => u.Lektor)
                .Include(u => u.Podrecznik)
                .FirstOrDefaultAsync(m => m.UczenKursId == id);

            if (uczenKurs == null)
            {
                return NotFound();
            }

            return View(uczenKurs);
        }

        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UczenKursId,UczenId,KursId,JezykId,RodzajKursuId,LektorId,PodrecznikId,Status")] UczenKurs uczenKurs)
        {
            if (string.IsNullOrWhiteSpace(uczenKurs.Status))
            {
                uczenKurs.Status = "aktywne";
            }
            ModelState.Remove(nameof(UczenKurs.Status));

            var kurs = await _context.Kurs
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.KursId == uczenKurs.KursId);
            if (kurs == null)
            {
                ModelState.AddModelError(nameof(UczenKurs.KursId), "Wybierz poprawny kurs.");
            }
            else
            {
                uczenKurs.JezykId = kurs.JezykId;
                uczenKurs.RodzajKursuId = kurs.RodzajKursuId;
                ModelState.Remove(nameof(UczenKurs.JezykId));
                ModelState.Remove(nameof(UczenKurs.RodzajKursuId));

                var lektorOk = await _context.LektorJezyk
                    .AsNoTracking()
                    .AnyAsync(lj => lj.LektorId == uczenKurs.LektorId && lj.JezykId == kurs.JezykId);
                if (!lektorOk)
                {
                    ModelState.AddModelError(nameof(UczenKurs.LektorId), "Lektor nie jest przypisany do języka kursu.");
                }

                var podrecznikOk = await _context.Podrecznik
                    .AsNoTracking()
                    .AnyAsync(p => p.PodrecznikId == uczenKurs.PodrecznikId && p.JezykId == kurs.JezykId);
                if (!podrecznikOk)
                {
                    ModelState.AddModelError(nameof(UczenKurs.PodrecznikId), "Podręcznik nie pasuje do języka kursu.");
                }
            }

            var hasActive = await _context.UczenKurs
                .AsNoTracking()
                .AnyAsync(uk => uk.UczenId == uczenKurs.UczenId && uk.Status == "aktywne");
            if (hasActive)
            {
                ModelState.AddModelError(nameof(UczenKurs.UczenId), "Uczeń już ma aktywny kurs indywidualny.");
            }

            if (ModelState.IsValid)
            {
                _context.Add(uczenKurs);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            await LoadLookupsAsync(uczenKurs);
            return View(uczenKurs);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uczenKurs = await _context.UczenKurs.FindAsync(id);
            if (uczenKurs == null)
            {
                return NotFound();
            }

            await LoadLookupsAsync(uczenKurs);
            return View(uczenKurs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UczenKursId,UczenId,KursId,JezykId,RodzajKursuId,LektorId,PodrecznikId,Status")] UczenKurs uczenKurs)
        {
            if (id != uczenKurs.UczenKursId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(uczenKurs.Status))
            {
                uczenKurs.Status = "aktywne";
            }
            ModelState.Remove(nameof(UczenKurs.Status));

            var kurs = await _context.Kurs
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.KursId == uczenKurs.KursId);
            if (kurs == null)
            {
                ModelState.AddModelError(nameof(UczenKurs.KursId), "Wybierz poprawny kurs.");
            }
            else
            {
                uczenKurs.JezykId = kurs.JezykId;
                uczenKurs.RodzajKursuId = kurs.RodzajKursuId;
                ModelState.Remove(nameof(UczenKurs.JezykId));
                ModelState.Remove(nameof(UczenKurs.RodzajKursuId));

                var lektorOk = await _context.LektorJezyk
                    .AsNoTracking()
                    .AnyAsync(lj => lj.LektorId == uczenKurs.LektorId && lj.JezykId == kurs.JezykId);
                if (!lektorOk)
                {
                    ModelState.AddModelError(nameof(UczenKurs.LektorId), "Lektor nie jest przypisany do języka kursu.");
                }

                var podrecznikOk = await _context.Podrecznik
                    .AsNoTracking()
                    .AnyAsync(p => p.PodrecznikId == uczenKurs.PodrecznikId && p.JezykId == kurs.JezykId);
                if (!podrecznikOk)
                {
                    ModelState.AddModelError(nameof(UczenKurs.PodrecznikId), "Podręcznik nie pasuje do języka kursu.");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(uczenKurs);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UczenKursExists(uczenKurs.UczenKursId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await LoadLookupsAsync(uczenKurs);
            return View(uczenKurs);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uczenKurs = await _context.UczenKurs
                .Include(u => u.Uczen)
                .Include(u => u.Kurs)
                .Include(u => u.Jezyk)
                .Include(u => u.RodzajKursu)
                .Include(u => u.Lektor)
                .Include(u => u.Podrecznik)
                .FirstOrDefaultAsync(m => m.UczenKursId == id);

            if (uczenKurs == null)
            {
                return NotFound();
            }

            return View(uczenKurs);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var uczenKurs = await _context.UczenKurs.FindAsync(id);
            if (uczenKurs != null)
            {
                _context.UczenKurs.Remove(uczenKurs);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Przypisanie zostało usunięte.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć przypisania, ponieważ jest powiązane z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        public async Task<IActionResult> LektorzyByJezyk(int jezykId)
        {
            var lektorzy = await _context.LektorJezyk
                .AsNoTracking()
                .Where(lj => lj.JezykId == jezykId)
                .Select(lj => new
                {
                    lj.LektorId,
                    FullName = lj.Lektor.Imie + " " + lj.Lektor.Nazwisko
                })
                .ToListAsync();

            var distinct = lektorzy
                .GroupBy(l => l.LektorId)
                .Select(g => g.First())
                .OrderBy(l => l.FullName);

            return Json(distinct);
        }

        public async Task<IActionResult> KursInfo(int kursId)
        {
            var kurs = await _context.Kurs
                .AsNoTracking()
                .Include(k => k.Jezyk)
                .Include(k => k.RodzajKursu)
                .FirstOrDefaultAsync(k => k.KursId == kursId);

            if (kurs == null)
            {
                return Json(null);
            }

            return Json(new
            {
                kurs.KursId,
                kurs.JezykId,
                JezykNazwa = kurs.Jezyk?.Nazwa,
                kurs.RodzajKursuId,
                RodzajKursuNazwa = kurs.RodzajKursu?.Nazwa
            });
        }

        public async Task<IActionResult> LektorzyByKurs(int kursId)
        {
            var kurs = await _context.Kurs
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.KursId == kursId);
            if (kurs == null)
            {
                return Json(Enumerable.Empty<object>());
            }

            var lektorzy = await _context.LektorJezyk
                .AsNoTracking()
                .Where(lj => lj.JezykId == kurs.JezykId)
                .Select(lj => new
                {
                    lj.LektorId,
                    FullName = lj.Lektor.Imie + " " + lj.Lektor.Nazwisko
                })
                .ToListAsync();

            var distinct = lektorzy
                .GroupBy(l => l.LektorId)
                .Select(g => g.First())
                .OrderBy(l => l.FullName);

            return Json(distinct);
        }

        public async Task<IActionResult> PodrecznikiByKurs(int kursId)
        {
            var kurs = await _context.Kurs
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.KursId == kursId);
            if (kurs == null)
            {
                return Json(Enumerable.Empty<object>());
            }

            var podreczniki = await _context.Podrecznik
                .AsNoTracking()
                .Where(p => p.JezykId == kurs.JezykId)
                .Select(p => new { p.PodrecznikId, p.Tytul })
                .OrderBy(p => p.Tytul)
                .ToListAsync();

            return Json(podreczniki);
        }

        private async Task LoadLookupsAsync(UczenKurs uczenKurs = null)
        {
            var rodzajeIndywidualneIds = await _context.RodzajKursu
                .AsNoTracking()
                .Where(r => EF.Functions.Like(r.Nazwa, "%Indywidual%"))
                .Select(r => r.RodzajKursuId)
                .ToListAsync();

            var kursyIndywidualne = await _context.Kurs
                .AsNoTracking()
                .Where(k => rodzajeIndywidualneIds.Contains(k.RodzajKursuId))
                .ToListAsync();

            var uczniowie = await _context.Uczen
                .AsNoTracking()
                .Select(u => new { u.UczenId, FullName = u.Imie + " " + u.Nazwisko })
                .ToListAsync();

            var lektorzy = Enumerable.Empty<object>();
            var podreczniki = Enumerable.Empty<object>();

            if (uczenKurs?.KursId > 0)
            {
                var kurs = await _context.Kurs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(k => k.KursId == uczenKurs.KursId);
                if (kurs != null)
                {
                    lektorzy = await _context.LektorJezyk
                        .AsNoTracking()
                        .Where(lj => lj.JezykId == kurs.JezykId)
                        .Select(lj => new
                        {
                            lj.LektorId,
                            FullName = lj.Lektor.Imie + " " + lj.Lektor.Nazwisko
                        })
                        .ToListAsync();

                    podreczniki = await _context.Podrecznik
                        .AsNoTracking()
                        .Where(p => p.JezykId == kurs.JezykId)
                        .Select(p => new { p.PodrecznikId, p.Tytul })
                        .ToListAsync();
                }
            }

            ViewData["UczenId"] = new SelectList(uczniowie, "UczenId", "FullName", uczenKurs?.UczenId);
            ViewData["KursId"] = new SelectList(kursyIndywidualne, "KursId", "NazwaKursu", uczenKurs?.KursId);
            ViewData["JezykId"] = new SelectList(_context.Jezyk.AsNoTracking(), "JezykId", "Nazwa", uczenKurs?.JezykId);
            ViewData["RodzajKursuId"] = new SelectList(
                _context.RodzajKursu.AsNoTracking().Where(r => rodzajeIndywidualneIds.Contains(r.RodzajKursuId)),
                "RodzajKursuId",
                "Nazwa",
                uczenKurs?.RodzajKursuId);
            ViewData["LektorId"] = new SelectList(lektorzy, "LektorId", "FullName", uczenKurs?.LektorId);
            ViewData["PodrecznikId"] = new SelectList(podreczniki, "PodrecznikId", "Tytul", uczenKurs?.PodrecznikId);
        }

        private bool UczenKursExists(int id)
        {
            return _context.UczenKurs.Any(e => e.UczenKursId == id);
        }
    }
}
