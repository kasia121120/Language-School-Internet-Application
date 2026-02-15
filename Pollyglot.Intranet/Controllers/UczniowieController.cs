using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Data.Data.Osoby;
using Pollyglot.Data.Data.Relacje;

namespace Pollyglot.Intranet.Controllers
{
    public class UczniowieController : Controller
    {
        private readonly PollyglotContext _context;

        public UczniowieController(PollyglotContext context)
        {
            _context = context;
        }

        // GET: Uczniowie
        public async Task<IActionResult> Index()
        {
            return View(await _context.Uczen.ToListAsync());
        }

        // GET: Uczniowie/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uczen = await _context.Uczen
                .Include(u => u.GrupaUczen)
                    .ThenInclude(g => g.Grupa)
                .Include(u => u.UczenKurs)
                    .ThenInclude(uk => uk.Kurs)
                .Include(u => u.UczenKurs)
                    .ThenInclude(uk => uk.Jezyk)
                .Include(u => u.UczenKurs)
                    .ThenInclude(uk => uk.Lektor)
                .Include(u => u.Obecnosc)
                    .ThenInclude(o => o.Zajecia)
                .Include(u => u.Ocena)
                    .ThenInclude(o => o.Zajecia)
                .FirstOrDefaultAsync(m => m.UczenId == id);
            if (uczen == null)
            {
                return NotFound();
            }

            return View(uczen);
        }

        // GET: Uczniowie/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Uczniowie/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UczenId,Imie,Nazwisko,Pesel,Email,Telefon,DataZapisu,Status")] Uczen uczen)
        {
            if (ModelState.IsValid)
            {
                _context.Add(uczen);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(uczen);
        }

        // GET: Uczniowie/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uczen = await _context.Uczen
                .Include(u => u.GrupaUczen)
                .Include(u => u.UczenKurs)
                .FirstOrDefaultAsync(u => u.UczenId == id);
            if (uczen == null)
            {
                return NotFound();
            }

            await LoadAssignmentLookupsAsync(uczen);
            return View(uczen);
        }

        // POST: Uczniowie/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("UczenId,Imie,Nazwisko,Pesel,Email,Telefon,DataZapisu,Status")] Uczen uczen,
            int? grupaId,
            int? kursIndywidualnyId)
        {
            if (id != uczen.UczenId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(uczen);

                    if (grupaId.HasValue)
                    {
                        var alreadyInGroup = await _context.GrupaUczen
                            .AnyAsync(g => g.UczenId == uczen.UczenId && g.GrupaId != grupaId.Value);

                        if (alreadyInGroup)
                        {
                            ModelState.AddModelError(string.Empty, "Uczeń jest już przypisany do innej grupy.");
                            await LoadAssignmentLookupsAsync(uczen, grupaId, kursIndywidualnyId);
                            return View(uczen);
                        }

                        var existingGroup = await _context.GrupaUczen
                            .FirstOrDefaultAsync(g => g.UczenId == uczen.UczenId && g.GrupaId == grupaId.Value);

                        if (existingGroup == null)
                        {
                            _context.GrupaUczen.Add(new GrupaUczen
                            {
                                UczenId = uczen.UczenId,
                                GrupaId = grupaId.Value,
                                Status = "aktywny",
                                DataDolaczenia = DateOnly.FromDateTime(DateTime.Today)
                            });
                        }
                    }

                    if (kursIndywidualnyId.HasValue)
                    {
                        var kurs = await _context.Kurs
                            .AsNoTracking()
                            .FirstOrDefaultAsync(k => k.KursId == kursIndywidualnyId.Value);

                        if (kurs != null)
                        {
                            var uczenKurs = await _context.UczenKurs
                                .FirstOrDefaultAsync(uk => uk.UczenId == uczen.UczenId);

                            var lektorId = await _context.LektorJezyk
                                .AsNoTracking()
                                .Where(lj => lj.JezykId == kurs.JezykId)
                                .Select(lj => lj.LektorId)
                                .FirstOrDefaultAsync();

                            var podrecznikId = await _context.Podrecznik
                                .AsNoTracking()
                                .Where(p => p.JezykId == kurs.JezykId)
                                .Select(p => p.PodrecznikId)
                                .FirstOrDefaultAsync();

                            if (lektorId == 0 || podrecznikId == 0)
                            {
                                ModelState.AddModelError(
                                    string.Empty,
                                    "Brak dostępnych lektorów lub podręczników dla wybranego języka.");
                                await LoadAssignmentLookupsAsync(uczen, grupaId, kursIndywidualnyId);
                                return View(uczen);
                            }

                            if (uczenKurs == null)
                            {
                                _context.UczenKurs.Add(new UczenKurs
                                {
                                    UczenId = uczen.UczenId,
                                    KursId = kurs.KursId,
                                    JezykId = kurs.JezykId,
                                    RodzajKursuId = kurs.RodzajKursuId,
                                    LektorId = lektorId,
                                    PodrecznikId = podrecznikId,
                                    Status = "aktywne"
                                });
                            }
                            else
                            {
                                uczenKurs.KursId = kurs.KursId;
                                uczenKurs.JezykId = kurs.JezykId;
                                uczenKurs.RodzajKursuId = kurs.RodzajKursuId;
                                if (uczenKurs.LektorId == 0)
                                {
                                    uczenKurs.LektorId = lektorId;
                                }
                                if (uczenKurs.PodrecznikId == 0)
                                {
                                    uczenKurs.PodrecznikId = podrecznikId;
                                }
                                if (string.IsNullOrWhiteSpace(uczenKurs.Status))
                                {
                                    uczenKurs.Status = "aktywne";
                                }
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UczenExists(uczen.UczenId))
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

            await LoadAssignmentLookupsAsync(uczen, grupaId, kursIndywidualnyId);
            return View(uczen);
        }

        // GET: Uczniowie/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var uczen = await _context.Uczen
                .FirstOrDefaultAsync(m => m.UczenId == id);
            if (uczen == null)
            {
                return NotFound();
            }

            return View(uczen);
        }

        // POST: Uczniowie/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var uczen = await _context.Uczen.FindAsync(id);
            if (uczen != null)
            {
                _context.Uczen.Remove(uczen);
            }

            try
            {
                await _context.SaveChangesAsync();
                TempData["Success"] = "Uczeń został usunięty.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException)
            {
                TempData["Error"] = "Nie można usunąć ucznia, ponieważ jest powiązany z innymi danymi.";
                return RedirectToAction(nameof(Details), new { id });
            }
        }

        private bool UczenExists(int id)
        {
            return _context.Uczen.Any(e => e.UczenId == id);
        }

        private async Task LoadAssignmentLookupsAsync(Uczen uczen, int? selectedGrupaId = null, int? selectedKursId = null)
        {
            var currentGroupId = selectedGrupaId
                ?? uczen.GrupaUczen?
                    .OrderByDescending(g => g.DataDolaczenia ?? DateOnly.MinValue)
                    .Select(g => (int?)g.GrupaId)
                    .FirstOrDefault();

            var currentKursId = selectedKursId ?? uczen.UczenKurs?.KursId;

            var grupy = await _context.Grupa
                .AsNoTracking()
                .OrderBy(g => g.Nazwa)
                .ToListAsync();

            var rodzajeIndywidualneIds = await _context.RodzajKursu
                .AsNoTracking()
                .Where(r => EF.Functions.Like(r.Nazwa, "%Indywidual%"))
                .Select(r => r.RodzajKursuId)
                .ToListAsync();

            var kursyIndywidualne = await _context.Kurs
                .AsNoTracking()
                .Where(k => rodzajeIndywidualneIds.Contains(k.RodzajKursuId))
                .OrderBy(k => k.NazwaKursu)
                .ToListAsync();

            ViewData["GrupaId"] = new SelectList(grupy, "GrupaId", "Nazwa", currentGroupId);
            ViewData["KursIndywidualnyId"] = new SelectList(kursyIndywidualne, "KursId", "NazwaKursu", currentKursId);
        }
    }
}
