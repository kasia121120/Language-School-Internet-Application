namespace Pollyglot.PortalWWW.Models.Shop;

public class KursOfertaVm
{
    public int KursId { get; set; }
    public string NazwaKursu { get; set; } = string.Empty;
    public string JezykNazwa { get; set; } = string.Empty;
    public string RodzajKursuNazwa { get; set; } = string.Empty;
    public string Poziom { get; set; } = string.Empty;
    public string Tryb { get; set; } = string.Empty;
    public decimal CenaMiesieczna { get; set; }
}
