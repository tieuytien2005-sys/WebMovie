using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;
using WebMovie.Models;
using WebMovie.Models.ApiDTOs;
using System.Text.RegularExpressions;

namespace WebMovie.Controllers.Api
{
    [ApiController]
    [Route("api/seats")]
    public class SeatsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SeatsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        // GET: api/seats/showtime/5
        [HttpGet("showtime/{showtimeId}")]
        public async Task<ActionResult<IEnumerable<SeatReadDTO>>> GetSeatsForShowtime(int showtimeId)
        {
            var showtime = await _context.Showtimes.FindAsync(showtimeId);
            if (showtime == null)
            {
                return NotFound(new { Message = "Showtime not found" });
            }

            var showtimeSeats = await _context.ShowtimeSeats
                .Include(ss => ss.Seat)
                .Where(ss => ss.ShowtimeId == showtimeId)
                .ToListAsync();

            var seatDTOs = showtimeSeats.Select(ss => new SeatReadDTO
            {
                Id = ss.Seat.Id, // Có thể dùng ss.Id nếu muốn trả về ID của ShowtimeSeat
                SeatNumber = $"{ss.Seat.Row}{ss.Seat.Number}",
                SeatType = ss.Seat.SeatType,
                Price = showtime.BasePrice + ss.Seat.SurchargeAmount,
                Status = ss.Status
            }).ToList();

            return Ok(seatDTOs);
        }

        // --- ADMIN APIs ---

        // POST: api/seats
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateSeats([FromBody] List<SeatCreateDTO> models)
        {
            if (!ModelState.IsValid || models == null || !models.Any())
            {
                return BadRequest(new { Message = "Invalid data or empty list." });
            }

            var seatsToAdd = new List<Seat>();
            var regex = new Regex(@"^([a-zA-Z]+)(\d+)$");

            foreach (var model in models)
            {
                // Tách SeatNumber VD: "A1" -> Row: "A", Number: 1
                var match = regex.Match(model.SeatNumber);
                string row = "";
                int number = 0;

                if (match.Success)
                {
                    row = match.Groups[1].Value.ToUpper();
                    number = int.Parse(match.Groups[2].Value);
                }
                else
                {
                    return BadRequest(new { Message = $"Invalid SeatNumber format for '{model.SeatNumber}'. Expected formats like 'A1', 'B12'." });
                }

                var seat = new Seat
                {
                    HallId = model.HallId,
                    Row = row,
                    Number = number,
                    SeatType = model.SeatType,
                    SurchargeAmount = model.SurchargeAmount,
                    RowIndex = model.RowIndex,
                    ColumnIndex = model.ColumnIndex
                };
                seatsToAdd.Add(seat);
            }

            _context.Seats.AddRange(seatsToAdd);
            await _context.SaveChangesAsync();

            return Ok(new { Message = $"{seatsToAdd.Count} seats created successfully." });
        }
    }
}
