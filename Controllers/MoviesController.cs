using hw3_ASP.NET.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace hw3_ASP.NET.Controllers
{
    public class MoviesController : Controller
    {
        private readonly HttpClient _httpClient;

        public MoviesController()
        {
            _httpClient = new HttpClient();
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(string title)
        {
            if (string.IsNullOrEmpty(title))
                return View();

            string apiKey = "874101ef";
            string url = $"http://www.omdbapi.com/?t={title}&apikey={apiKey}";

            var response = await _httpClient.GetAsync(url);
            var json = await response.Content.ReadAsStringAsync();

            var movie = JsonSerializer.Deserialize<Movie>(json);

            return View(movie);
        }
    }
}
