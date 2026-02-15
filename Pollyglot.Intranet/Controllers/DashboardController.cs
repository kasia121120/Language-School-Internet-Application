using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.Intranet.Models.ViewModels;

namespace Pollyglot.Intranet.Controllers;

public class DashboardController : Controller
{
    private readonly PollyglotContext _context;

    public DashboardController(PollyglotContext context)
    {
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var monthStart = new DateOnly(today.Year, today.Month, 1);
        var monthEnd = monthStart.AddMonths(1);

        var uczniowieQuery = _context.Uczen.AsNoTracking();
        var lektorzyQuery = _context.Lektor.AsNoTracking();
        var grupyQuery = _context.Grupa.AsNoTracking();
        var zajeciaQuery = _context.Zajecia.AsNoTracking();
        var platnosciQuery = _context.Platnosc.AsNoTracking();
        var jezykiQuery = _context.Jezyk.AsNoTracking();

        var vm = new DashboardViewModel
        {
            LiczbaAktywnychUczniow = await uczniowieQuery
                .CountAsync(u => u.Status != null && u.Status.ToLower() == "aktywny"),
            LiczbaLektorow = await lektorzyQuery.CountAsync(l => l.Aktywny == true),
            LiczbaGrup = await grupyQuery.CountAsync(g => g.Status == null || g.Status.ToLower() == "aktywna"),
            LiczbaJezykow = await jezykiQuery.CountAsync(),
            LiczbaZajecDzisiaj = await zajeciaQuery.CountAsync(z => z.Data == today),
            LiczbaZajecWTymMiesiacu = await zajeciaQuery.CountAsync(z => z.Data >= monthStart && z.Data < monthEnd),
            SumaPlatnosciWTymMiesiacu = await platnosciQuery
                .Where(p => p.DataPlatnosci.HasValue && p.DataPlatnosci.Value >= monthStart && p.DataPlatnosci.Value < monthEnd)
                .SumAsync(p => (decimal?)p.Kwota) ?? 0m,
            LiczbaZaleglychPlatnosci = await platnosciQuery
                .CountAsync(p => p.Status != null && p.Status.ToLower().Contains("zaleg"))
        };

        var najblizsze = await _context.Zajecia
            .AsNoTracking()
            .Where(z => z.Data >= today)
            .Include(z => z.Grupa)
            .Include(z => z.Uczen)
            .Include(z => z.Lektor)
            .Include(z => z.Sala)
            .OrderBy(z => z.Data)
            .ThenBy(z => z.GodzinaStart)
            .Take(8)
            .Select(z => new ZajecieListItemVm
            {
                Data = z.Data,
                GodzinaStart = z.GodzinaStart,
                Temat = z.Temat ?? string.Empty,
                Tryb = z.Tryb ?? string.Empty,
                NazwaGrupy = z.Grupa != null ? z.Grupa.Nazwa : null,
                Uczen = z.Uczen != null ? z.Uczen.Imie + " " + z.Uczen.Nazwisko : null,
                Lektor = z.Lektor != null ? z.Lektor.Imie + " " + z.Lektor.Nazwisko : null,
                Sala = z.Sala != null ? z.Sala.Nazwa : null
            })
            .ToListAsync();

        vm.NajblizszeZajecia = najblizsze;

        ViewData["Title"] = "Dashboard";
        return View(vm);
    }
}
