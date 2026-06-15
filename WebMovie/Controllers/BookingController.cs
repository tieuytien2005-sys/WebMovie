using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;
using WebMovie.Models;

namespace WebMovie.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Booking/SelectSeat
        public IActionResult SelectSeat(int showtimeId)
        {
            ViewData["ShowtimeId"] = showtimeId;
            return View();
        }

        // GET: /Booking/Checkout
        public IActionResult Checkout()
        {
            return View();
        }

        // POST: /Booking/ProcessPayment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProcessPayment(string paymentMethod, string promoCode, string cardNumber, string cardName, string cardExpiry, string cardCvv)
        {
            // Payment processing simulation
            return RedirectToAction("Success");
        }

        // GET: /Booking/Success
        public IActionResult Success()
        {
            return View();
        }
    }
}
