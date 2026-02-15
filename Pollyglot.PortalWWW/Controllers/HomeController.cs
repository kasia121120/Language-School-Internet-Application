using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Pollyglot.PortalWWW.Models;
using Pollyglot.PortalWWW.Models.News;

namespace Pollyglot.PortalWWW.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult Kursy()
        {
            return View();
        }

        public IActionResult ONas()
        {
            return View();
        }

        public IActionResult Aktualnosci()
        {
            return View(NewsArticles.All);
        }

        public IActionResult Artykul(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var article = NewsArticles.All.FirstOrDefault(a => a.Slug == id);
            if (article == null)
            {
                return NotFound();
            }

            return View(article);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
