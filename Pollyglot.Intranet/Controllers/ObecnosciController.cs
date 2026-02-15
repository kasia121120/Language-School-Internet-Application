using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Zajecia;

namespace Pollyglot.Intranet.Controllers
{
    public class ObecnosciController : Controller
    {
        private readonly PollyglotContext _context;

        public ObecnosciController(PollyglotContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? uczenId, int? zajeciaId)
        {
            var query = _context.Obecnosc
                .Include(o => o.Uczen)
                .Include(o => o.Zajecia)
                .AsNoTracking();

            if (uczenId.HasValue)
            {
                query = query.Where(o => o.UczenId == uczenId.Value);
            }

            if (zajeciaId.HasValue)
            {
                query = query.Where(o => o.ZajeciaId == zajeciaId.Value);
            }

            return View(await query.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var obecnosc = await _context.Obecnosc
                .Include(o => o.Uczen)
                .Include(o => o.Zajecia)
                .FirstOrDefaultAsync(m => m.ObecnoscId == id);
            if (obecnosc == null)
            {
                return NotFound();
            }

            return View(obecnosc);
        }

        public async Task<IActionResult> Create(int? uczenId, int? zajeciaId)
        {
            await LoadLookupsAsync(uczenId, zajeciaId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ObecnoscId,ZajeciaId,UczenId,Status,Uwagi,RecordStatus")] Obecnosc obecnosc)
        {
            if (string.IsNullOrWhiteSpace(obecnosc.RecordStatus))
            {
                obecnosc.RecordStatus = "aktywna";
            }

            if (ModelState.IsValid)
            {
                _context.Add(obecnosc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadLookupsAsync(obecnosc.UczenId, obecnosc.ZajeciaId);
            return View(obecnosc);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var obecnosc = await _context.Obecnosc.FindAsync(id);
            if (obecnosc == null)
            {
                return NotFound();
            }
            await LoadLookupsAsync(obecnosc.UczenId, obecnosc.ZajeciaId);
            return View(obecnosc);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ObecnoscId,ZajeciaId,UczenId,Status,Uwagi,RecordStatus")] Obecnosc obecnosc)
        {
            if (id != obecnosc.ObecnoscId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(obecnosc.RecordStatus))
            {
                obecnosc.RecordStatus = "aktywna";
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(obecnosc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ObecnoscExists(obecnosc.ObecnoscId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await LoadLookupsAsync(obecnosc.UczenId, obecnosc.ZajeciaId);
            return View(obecnosc);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var obecnosc = await _context.Obecnosc
                .Include(o => o.Uczen)
                .Include(o => o.Zajecia)
                .FirstOrDefaultAsync(m => m.ObecnoscId == id);
            if (obecnosc == null)
            {
                return NotFound();
            }

            return View(obecnosc);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var obecnosc = await _context.Obecnosc.FindAsync(id);
            if (obecnosc != null)
            {
                _context.Obecnosc.Remove(obecnosc);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Obecność została usunięta.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć obecności, ponieważ jest powiązana z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private async Task LoadLookupsAsync(int? uczenId = null, int? zajeciaId = null)
        {
            var uczniowie = await _context.Uczen
                .AsNoTracking()
                .Select(u => new { u.UczenId, FullName = u.Imie + " " + u.Nazwisko })
                .ToListAsync();

            var zajecia = await _context.Zajecia
                .AsNoTracking()
                .Select(z => new { z.ZajeciaId, z.Data, z.Temat })
                .ToListAsync();

            var zajeciaLabels = zajecia.Select(z => new
            {
                z.ZajeciaId,
                Label = $"{(z.Data.HasValue ? z.Data.Value.ToString("yyyy-MM-dd") : "—")} • {(string.IsNullOrWhiteSpace(z.Temat) ? "Bez tematu" : z.Temat)}"
            });

            ViewData["UczenId"] = new SelectList(uczniowie, "UczenId", "FullName", uczenId);
            ViewData["ZajeciaId"] = new SelectList(zajeciaLabels, "ZajeciaId", "Label", zajeciaId);
        }

        private bool ObecnoscExists(int id)
        {
            return _context.Obecnosc.Any(e => e.ObecnoscId == id);
        }
    }
}
