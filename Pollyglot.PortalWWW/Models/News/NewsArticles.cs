namespace Pollyglot.PortalWWW.Models.News;

public static class NewsArticles
{
    public static readonly List<NewsArticle> All = new()
    {
        new NewsArticle
        {
            Slug = "nowy-semestr-hiszpanski",
            Category = "Kursy",
            Title = "Nowy semestr kursu hiszpańskiego",
            Date = "1 grudnia 2025",
            Summary = "Zapraszamy na zajęcia dla początkujących i średniozaawansowanych.",
            Paragraphs = new List<string>
            {
                "Nowy semestr startuje z odświeżonym planem zajęć oraz blokami konwersacyjnymi, które pomagają szybciej przejść od teorii do swobodnej komunikacji.",
                "Zajęcia prowadzimy w kameralnych grupach, dzięki czemu każdy uczestnik ma czas na praktykę i bieżący feedback od lektora.",
                "W ramach kursu otrzymasz materiały PDF, zestawy słownictwa i zadania do samodzielnej pracy pomiędzy spotkaniami."
            }
        },
        new NewsArticle
        {
            Slug = "bezplatna-lekcja-probna-online",
            Category = "Promocje",
            Title = "Bezpłatna lekcja próbna online",
            Date = "28 listopada 2025",
            Summary = "Sprawdź naszą metodę i poznaj świeżego lektora.",
            Paragraphs = new List<string>
            {
                "Dajemy możliwość sprawdzenia zajęć na żywo bez zobowiązań. Podczas próbnej lekcji poznasz styl pracy lektora i sposób prowadzenia kursu.",
                "Spotkanie trwa 30 minut i jest nastawione na rozmowę, sprawdzenie poziomu oraz omówienie Twoich celów językowych.",
                "Po lekcji otrzymasz rekomendacje poziomu i propozycję ścieżki nauki dopasowanej do Twoich potrzeb."
            }
        },
        new NewsArticle
        {
            Slug = "dlaczego-imersja-jezykowa",
            Category = "Aktualności",
            Title = "Dlaczego imersja językowa jest ważna?",
            Date = "25 listopada 2025",
            Summary = "Przeczytaj więcej o tym, jak otaczanie się językiem wpływa na naukę.",
            Paragraphs = new List<string>
            {
                "Imersja językowa to kontakt z językiem na co dzień: słuchanie, czytanie i mówienie w naturalnych sytuacjach.",
                "Im więcej mikro‑kontaktów z językiem, tym szybciej budujesz automatyzm i pewność siebie w rozmowie.",
                "W Pollyglot łączymy zajęcia na żywo z materiałami do pracy w domu, aby utrzymać rytm nauki pomiędzy spotkaniami."
            }
        }
    };
}
