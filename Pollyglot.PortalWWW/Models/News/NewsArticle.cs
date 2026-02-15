namespace Pollyglot.PortalWWW.Models.News;

public class NewsArticle
{
    public string Slug { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<string> Paragraphs { get; set; } = new();
}
