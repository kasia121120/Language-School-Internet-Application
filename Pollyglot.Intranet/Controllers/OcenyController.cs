using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Zajecia;

namespace Pollyglot.Intranet.Controllers
{
    public class OcenyController : Controller
    {
        private readonly PollyglotContext _context;

        public OcenyController(PollyglotContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? uczenId, int? zajeciaId)
        {
            var query = _context.Ocena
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

            var ocena = await _context.Ocena
                .Include(o => o.Uczen)
                .Include(o => o.Zajecia)
                .FirstOrDefaultAsync(m => m.OcenaId == id);
            if (ocena == null)
            {
                return NotFound();
            }

            return View(ocena);
        }

        public async Task<IActionResult> Create(int? uczenId, int? zajeciaId)
        {
            await LoadLookupsAsync(uczenId, zajeciaId);
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OcenaId,ZajeciaId,UczenId,Rodzaj,Wartosc,TematOceny,DataOceny,Status")] Ocena ocena)
        {
            if (string.IsNullOrWhiteSpace(ocena.Status))
            {
                ocena.Status = "aktywna";
            }

            if (ModelState.IsValid)
            {
                _context.Add(ocena);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadLookupsAsync(ocena.UczenId, ocena.ZajeciaId);
            return View(ocena);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ocena = await _context.Ocena.FindAsync(id);
            if (ocena == null)
            {
                return NotFound();
            }
            await LoadLookupsAsync(ocena.UczenId, ocena.ZajeciaId);
            return View(ocena);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OcenaId,ZajeciaId,UczenId,Rodzaj,Wartosc,TematOceny,DataOceny,Status")] Ocena ocena)
        {
            if (id != ocena.OcenaId)
            {
                return NotFound();
            }

            if (string.IsNullOrWhiteSpace(ocena.Status))
            {
                ocena.Status = "aktywna";
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(ocena);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OcenaExists(ocena.OcenaId))
                    {
                        return NotFound();
                    }
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            await LoadLookupsAsync(ocena.UczenId, ocena.ZajeciaId);
            return View(ocena);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ocena = await _context.Ocena
                .Include(o => o.Uczen)
                .Include(o => o.Zajecia)
                .FirstOrDefaultAsync(m => m.OcenaId == id);
            if (ocena == null)
            {
                return NotFound();
            }

            return View(ocena);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ocena = await _context.Ocena.FindAsync(id);
            if (ocena != null)
            {
                _context.Ocena.Remove(ocena);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Ocena została usunięta.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć oceny, ponieważ jest powiązana z innymi danymi.";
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

        private bool OcenaExists(int id)
        {
            return _context.Ocena.Any(e => e.OcenaId == id);
        }
    }
}
