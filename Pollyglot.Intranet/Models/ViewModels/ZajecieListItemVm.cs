namespace Pollyglot.Intranet.Models.ViewModels;

public class ZajecieListItemVm
{
    public DateOnly? Data { get; set; }
    public TimeOnly? GodzinaStart { get; set; }
    public string Temat { get; set; } = string.Empty;
    public string Tryb { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? NazwaGrupy { get; set; }
    public string? Uczen { get; set; }
    public string? Lektor { get; set; }
    public string? Sala { get; set; }
}
