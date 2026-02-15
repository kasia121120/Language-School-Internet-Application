using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pollyglot.Data.Data;
using Pollyglot.PortalWWW.Helpers;
using Pollyglot.PortalWWW.Models.Shop;

namespace Pollyglot.PortalWWW.Controllers;

public class KoszykController : Controller
{
    private const string CartKey = "KOSZYK";
    private readonly PollyglotContext _context;

    public KoszykController(PollyglotContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var items = GetCart();
        var vm = new CartVm { Items = items };
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Dodaj(int id)
    {
        var kurs = await _context.Kurs
            .AsNoTracking()
            .Include(k => k.Jezyk)
            .Include(k => k.RodzajKursu)
            .FirstOrDefaultAsync(k => k.KursId == id);

        if (kurs == null)
        {
            return NotFound();
        }

        var items = GetCart();
        var existing = items.FirstOrDefault(x => x.KursId == id);
        if (existing != null)
        {
            existing.Ilosc += 1;
        }
        else
        {
            items.Add(new CartItemVm
            {
                KursId = kurs.KursId,
                NazwaKursu = kurs.NazwaKursu,
                JezykNazwa = kurs.Jezyk?.Nazwa ?? string.Empty,
                RodzajKursuNazwa = kurs.RodzajKursu?.Nazwa ?? string.Empty,
                CenaMiesieczna = kurs.CenaMiesieczna ?? 0m,
                Ilosc = 1
            });
        }

        SaveCart(items);
        TempData["Success"] = "Dodano do koszyka.";
        return RedirectToAction("Kursy", "Oferta");
    }

    [HttpGet]
    public IActionResult Usun(int id)
    {
        var items = GetCart();
        var existing = items.FirstOrDefault(x => x.KursId == id);
        if (existing != null)
        {
            items.Remove(existing);
            SaveCart(items);
            TempData["Success"] = "Usunieto pozycje z koszyka.";
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Wyczysc()
    {
        HttpContext.Session.Remove(CartKey);
        TempData["Success"] = "Koszyk zostal wyczyszczony.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Zamow()
    {
        var items = GetCart();
        if (items.Count == 0)
        {
            TempData["Error"] = "Koszyk jest pusty. Dodaj kurs przed zamowieniem.";
            return RedirectToAction(nameof(Index));
        }

        var vm = new CartVm { Items = items };
        HttpContext.Session.Remove(CartKey);
        return View("Potwierdzenie", vm);
    }

    private List<CartItemVm> GetCart()
    {
        return HttpContext.Session.GetObject<List<CartItemVm>>(CartKey) ?? new List<CartItemVm>();
    }

    private void SaveCart(List<CartItemVm> items)
    {
        HttpContext.Session.SetObject(CartKey, items);
    }
}
