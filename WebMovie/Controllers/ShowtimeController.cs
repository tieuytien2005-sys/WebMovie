using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;

namespace WebMovie.Controllers
{
    public class ShowtimeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ShowtimeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Showtime
        public async Task<IActionResult> Index(int? movieId)
        {
            ViewData["MovieId"] = movieId;
            // Fetch showtimes grouped by Cinema or just let View render mock/interactive design
            return View();
        }
    }
}
