using Microsoft.AspNetCore.Http; 
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Cinema_task.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CinemaController : Controller
    {
        private ApplicationDbContext _context = new();
        public IActionResult Index()
        {
            var cinemas = _context.Cinemas.AsNoTracking().AsQueryable();
            return View(cinemas.Select(e => new
            {
                e.Id,
                e.Name,
                e.Description,
                e.status,

            }).AsEnumerable());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Create(Cinema cinema, IFormFile file)
        {
            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//images", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                cinema.Img = fileName;

                _context.Cinemas.Add(cinema);
                _context.SaveChanges();

            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cinema = _context.Cinemas.Find(id);

            if (cinema is null)
                return RedirectToAction("NotFoundPage","Home");

            return View(cinema);
        }

        [HttpPost]
        public IActionResult Edit(Cinema cinema, IFormFile file)
        {
            var brandInDB = _context.Cinemas.AsNoTracking().FirstOrDefault(e => e.Id == cinema.Id);

            if (brandInDB is null)
                return RedirectToAction("NotFoundPage", "Home");

            if (file is not null)
            {
                if (file.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot//images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }

                    cinema.Img = fileName;
                }
            }
            else
            {
                cinema.Img = brandInDB.Img;
            }

            _context.Cinemas.Update(cinema);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var cinema = _context.Cinemas.Find(id);

            if (cinema is null)
                return RedirectToAction("NotFoundPage", "Home");

            _context.Cinemas.Remove(cinema);
            _context.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}







