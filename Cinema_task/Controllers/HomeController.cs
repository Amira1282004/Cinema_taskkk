using System.Diagnostics;
using Cinema_task.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Cinema_task.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private ApplicationDbContext _context = new ();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(FilterVM FilterVM)
        {
            var Movie = _context.Movies.AsQueryable();
            var Categories = _context.Categories.AsQueryable();
            Movie = Movie.Include(e => e.Category);
            if (FilterVM.MovieName is not null)
            {
                Movie = Movie.Where(e => e.Name.Contains(FilterVM.MovieName));
            }
            if (FilterVM.CategoryId > 0)
            {
                Movie = Movie.Where(e => e.CategoryId == FilterVM.CategoryId);
            }

            ViewBag.Categories = Categories;
            return View(Movie.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
