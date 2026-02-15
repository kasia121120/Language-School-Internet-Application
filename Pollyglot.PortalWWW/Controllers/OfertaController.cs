using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.PortalWWW.Models.Shop;

namespace Pollyglot.PortalWWW.Controllers;

public class OfertaController : Controller
{
    private readonly PollyglotContext _context;

    public OfertaController(PollyglotContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Kursy([FromQuery] KursOfertaFilterVm filter)
    {
        var query = _context.Kurs
            .AsNoTracking()
            .Include(k => k.Jezyk)
            .Include(k => k.RodzajKursu)
            .AsQueryable();

        if (filter.JezykId.HasValue)
        {
            query = query.Where(k => k.JezykId == filter.JezykId.Value);
        }

        if (filter.RodzajKursuId.HasValue)
        {
            query = query.Where(k => k.RodzajKursuId == filter.RodzajKursuId.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter.Poziom))
        {
            query = query.Where(k => k.Poziom == filter.Poziom);
        }

        if (!string.IsNullOrWhiteSpace(filter.Tryb))
        {
            query = query.Where(k => k.Tryb == filter.Tryb);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            query = query.Where(k => k.NazwaKursu.Contains(filter.Search));
        }

        var kursy = await query
            .Select(k => new KursOfertaVm
            {
                KursId = k.KursId,
                NazwaKursu = k.NazwaKursu,
                JezykNazwa = k.Jezyk != null ? k.Jezyk.Nazwa : string.Empty,
                RodzajKursuNazwa = k.RodzajKursu != null ? k.RodzajKursu.Nazwa : string.Empty,
                Poziom = k.Poziom ?? string.Empty,
                Tryb = k.Tryb ?? string.Empty,
                CenaMiesieczna = k.CenaMiesieczna ?? 0m
            })
            .ToListAsync();

        var jezyki = await _context.Jezyk
            .AsNoTracking()
            .OrderBy(j => j.Nazwa)
            .ToListAsync();

        var rodzaje = await _context.RodzajKursu
            .AsNoTracking()
            .OrderBy(r => r.Nazwa)
            .ToListAsync();

        var pageVm = new OfertaKursowPageVm
        {
            Kursy = kursy,
            Filter = filter,
            Jezyki = new SelectList(jezyki, "JezykId", "Nazwa", filter.JezykId),
            Rodzaje = new SelectList(rodzaje, "RodzajKursuId", "Nazwa", filter.RodzajKursuId)
        };

        return View(pageVm);
    }
}
