using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;

namespace WebMovie.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Admin/Admin or /Admin
        public async Task<IActionResult> Index()
        {
            // Gather statistics
            ViewBag.TotalMovies = await _context.Movies.CountAsync();
            ViewBag.TotalShowtimes = await _context.Showtimes.CountAsync();
            ViewBag.TotalBookings = await _context.Bookings.CountAsync();
            ViewBag.TotalRevenue = await _context.Payments.SumAsync(p => p.Amount);

            return View();
        }

        // GET: /Admin/Admin/Movies
        public async Task<IActionResult> Movies()
        {
            var movies = await _context.Movies.ToListAsync();
            return View(movies);
        }

        // GET: /Admin/Admin/Showtimes
        public async Task<IActionResult> Showtimes()
        {
            var showtimes = await _context.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                .ThenInclude(h => h.Cinema)
                .ToListAsync();
            return View(showtimes);
        }
    }
}
