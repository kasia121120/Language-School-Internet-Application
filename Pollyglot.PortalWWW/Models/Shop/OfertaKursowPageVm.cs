using System.Linq;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Pollyglot.PortalWWW.Models.Shop;

public class OfertaKursowPageVm
{
    public List<KursOfertaVm> Kursy { get; set; } = new();
    public KursOfertaFilterVm Filter { get; set; } = new();
    public SelectList Jezyki { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());
    public SelectList Rodzaje { get; set; } = new SelectList(Enumerable.Empty<SelectListItem>());
}
