using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;
using WebMovie.Models;

namespace WebMovie.Controllers
{
    public class MovieController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MovieController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Movie
        public async Task<IActionResult> Index()
        {
            var movies = await _context.Movies.ToListAsync();
            return View(movies);
        }

        // GET: /Movie/Details/{id}
        public async Task<IActionResult> Details(int id)
        {
            var movie = await _context.Movies
                .Include(m => m.Reviews)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                // For demo/prototype purposes, if not found, we can return the view with mock or return NotFound
                return View();
            }

            return View(movie);
        }

        // GET: /Movie/Search
        public async Task<IActionResult> Search(string q)
        {
            ViewData["SearchQuery"] = q;
            var query = _context.Movies.AsQueryable();

            if (!string.IsNullOrEmpty(q))
            {
                q = q.ToLower();
                query = query.Where(m => m.Title.ToLower().Contains(q) || m.Genre.ToLower().Contains(q));
            }

            var results = await query.ToListAsync();
            return View("Index", results);
        }
    }
}
