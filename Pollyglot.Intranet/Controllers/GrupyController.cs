using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Organizacja;
using Pollyglot.Data.Data.Relacje;

namespace Pollyglot.Intranet.Controllers
{
    public class GrupyController : Controller
    {
        private readonly PollyglotContext _context;

        public GrupyController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Grupy
        public async Task<IActionResult> Index()
        {
            var pollyglotContext = _context.Grupa.Include(g => g.Kurs).Include(g => g.Lektor).Include(g => g.Podrecznik).Include(g => g.Sala);
            return View(await pollyglotContext.ToListAsync());
        }

        // GET: Grupy/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupa = await _context.Grupa
                .Include(g => g.Kurs)
                .Include(g => g.Lektor)
                .Include(g => g.Podrecznik)
                .Include(g => g.Sala)
                .Include(g => g.GrupaUczen)
                    .ThenInclude(gu => gu.Uczen)
                .FirstOrDefaultAsync(m => m.GrupaId == id);
            if (grupa == null)
            {
                return NotFound();
            }

            return View(grupa);
        }

        // GET: Grupy/Create
        public async Task<IActionResult> Create()
        {
            await LoadLookupsAsync();
            return View();
        }

        // POST: Grupy/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("GrupaId,KursId,LektorId,SalaId,PodrecznikId,Nazwa,DzienTygodnia,GodzinaStart,GodzinaKoniec,Tryb,Status")] Grupa grupa)
        {
            if (ModelState.IsValid)
            {
                _context.Add(grupa);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            await LoadLookupsAsync(grupa);
            return View(grupa);
        }

        // GET: Grupy/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupa = await _context.Grupa.FindAsync(id);
            if (grupa == null)
            {
                return NotFound();
            }
            await LoadLookupsAsync(grupa);
            return View(grupa);
        }

        // POST: Grupy/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("GrupaId,KursId,LektorId,SalaId,PodrecznikId,Nazwa,DzienTygodnia,GodzinaStart,GodzinaKoniec,Tryb,Status")] Grupa grupa)
        {
            if (id != grupa.GrupaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(grupa);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GrupaExists(grupa.GrupaId))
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
            await LoadLookupsAsync(grupa);
            return View(grupa);
        }

        // GET: Grupy/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupa = await _context.Grupa
                .Include(g => g.Kurs)
                .Include(g => g.Lektor)
                .Include(g => g.Podrecznik)
                .Include(g => g.Sala)
                .FirstOrDefaultAsync(m => m.GrupaId == id);
            if (grupa == null)
            {
                return NotFound();
            }

            return View(grupa);
        }

        // POST: Grupy/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var grupa = await _context.Grupa.FindAsync(id);
            if (grupa != null)
            {
                _context.Grupa.Remove(grupa);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Grupa została usunięta.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć grupy, ponieważ jest powiązana z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        // GET: Grupy/DodajUcznia/5
        public async Task<IActionResult> DodajUcznia(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var grupa = await _context.Grupa.FindAsync(id);
            if (grupa == null)
            {
                return NotFound();
            }

            var uczniowieWGrupie = await _context.GrupaUczen
                .Where(gu => gu.GrupaId == grupa.GrupaId)
                .Select(gu => gu.UczenId)
                .ToListAsync();

            var uczniowie = await _context.Uczen
                .AsNoTracking()
                .Where(u => !uczniowieWGrupie.Contains(u.UczenId))
                .Select(u => new { u.UczenId, FullName = u.Imie + " " + u.Nazwisko })
                .ToListAsync();

            ViewData["GrupaNazwa"] = grupa.Nazwa;
            ViewData["UczenId"] = new SelectList(uczniowie, "UczenId", "FullName");

            return View(new GrupaUczen { GrupaId = grupa.GrupaId });
        }

        // POST: Grupy/DodajUcznia/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DodajUcznia([Bind("GrupaId,UczenId")] GrupaUczen grupaUczen)
        {
            var grupa = await _context.Grupa.FindAsync(grupaUczen.GrupaId);
            if (grupa == null)
            {
                return NotFound();
            }

            ModelState.Remove(nameof(GrupaUczen.Status));

            if (grupaUczen.UczenId == 0)
            {
                ModelState.AddModelError(nameof(grupaUczen.UczenId), "Wybierz ucznia.");
            }

            var exists = await _context.GrupaUczen
                .AnyAsync(gu => gu.GrupaId == grupaUczen.GrupaId && gu.UczenId == grupaUczen.UczenId);
            if (exists)
            {
                ModelState.AddModelError(nameof(grupaUczen.UczenId), "Uczeń jest już przypisany do tej grupy.");
            }

            var alreadyInGroup = await _context.GrupaUczen
                .AnyAsync(gu => gu.UczenId == grupaUczen.UczenId && gu.GrupaId != grupaUczen.GrupaId);
            if (alreadyInGroup)
            {
                ModelState.AddModelError(nameof(grupaUczen.UczenId), "Uczeń jest już przypisany do innej grupy.");
            }

            if (!ModelState.IsValid)
            {
                var uczniowieWGrupie = await _context.GrupaUczen
                    .Where(gu => gu.GrupaId == grupa.GrupaId)
                    .Select(gu => gu.UczenId)
                    .ToListAsync();

                var uczniowie = await _context.Uczen
                    .AsNoTracking()
                    .Where(u => !uczniowieWGrupie.Contains(u.UczenId))
                    .Select(u => new { u.UczenId, FullName = u.Imie + " " + u.Nazwisko })
                    .ToListAsync();

                ViewData["GrupaNazwa"] = grupa.Nazwa;
                ViewData["UczenId"] = new SelectList(uczniowie, "UczenId", "FullName", grupaUczen.UczenId);
                return View(grupaUczen);
            }

            grupaUczen.Status = "aktywny";
            grupaUczen.DataDolaczenia = DateOnly.FromDateTime(DateTime.Today);

            _context.GrupaUczen.Add(grupaUczen);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = grupaUczen.GrupaId });
        }

        private bool GrupaExists(int id)
        {
            return _context.Grupa.Any(e => e.GrupaId == id);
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

        private async Task LoadLookupsAsync(Grupa grupa = null)
        {
            var rodzajeGrupoweIds = await _context.RodzajKursu
                .AsNoTracking()
                .Where(r => EF.Functions.Like(r.Nazwa, "%Grupowy%"))
                .Select(r => r.RodzajKursuId)
                .ToListAsync();

            var kursyGrupowe = await _context.Kurs
                .AsNoTracking()
                .Where(k => rodzajeGrupoweIds.Contains(k.RodzajKursuId))
                .OrderBy(k => k.NazwaKursu)
                .ToListAsync();

            var lektorzy = Enumerable.Empty<object>();
            var podreczniki = Enumerable.Empty<object>();

            if (grupa?.KursId > 0)
            {
                var kurs = await _context.Kurs
                    .AsNoTracking()
                    .FirstOrDefaultAsync(k => k.KursId == grupa.KursId);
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

            ViewData["KursId"] = new SelectList(kursyGrupowe, "KursId", "NazwaKursu", grupa?.KursId);
            ViewData["LektorId"] = new SelectList(lektorzy, "LektorId", "FullName", grupa?.LektorId);
            ViewData["PodrecznikId"] = new SelectList(podreczniki, "PodrecznikId", "Tytul", grupa?.PodrecznikId);
            ViewData["SalaId"] = new SelectList(_context.Sala, "SalaId", "Nazwa", grupa?.SalaId);
        }
    }
}


