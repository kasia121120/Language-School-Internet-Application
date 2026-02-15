using System.Collections.Generic;

namespace Pollyglot.Intranet.Models.ViewModels;

public class DashboardViewModel
{
    public int LiczbaAktywnychUczniow { get; set; }
    public int LiczbaLektorow { get; set; }
    public int LiczbaGrup { get; set; }
    public int LiczbaJezykow { get; set; }
    public int LiczbaZajecDzisiaj { get; set; }
    public int LiczbaZajecWTymMiesiacu { get; set; }
    public decimal? SumaPlatnosciWTymMiesiacu { get; set; }
    public int LiczbaZaleglychPlatnosci { get; set; }
    public List<ZajecieListItemVm> NajblizszeZajecia { get; set; } = new();
}
