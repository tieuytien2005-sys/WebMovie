using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;
using WebMovie.Models;
using WebMovie.Models.ApiDTOs;

namespace WebMovie.Controllers.Api
{
    [ApiController]
    [Route("api/showtimes")]
    public class ShowtimesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ShowtimesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        // GET: api/showtimes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShowtimeReadDTO>>> GetShowtimes()
        {
            var showtimes = await _context.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                    .ThenInclude(h => h.Cinema)
                .ToListAsync();

            var showtimeDTOs = showtimes.Select(s => new ShowtimeReadDTO
            {
                Id = s.Id,
                MovieTitle = s.Movie?.Title ?? "Unknown Movie",
                CinemaName = s.Hall?.Cinema?.Name ?? "Unknown Cinema",
                HallName = s.Hall?.Name ?? "Unknown Hall",
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                BasePrice = s.BasePrice,
                Status = s.Status
            }).ToList();

            return Ok(showtimeDTOs);
        }

        // GET: api/showtimes/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShowtimeReadDTO>> GetShowtime(int id)
        {
            var s = await _context.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                    .ThenInclude(h => h.Cinema)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (s == null)
            {
                return NotFound(new { Message = "Showtime not found" });
            }

            var showtimeDTO = new ShowtimeReadDTO
            {
                Id = s.Id,
                MovieTitle = s.Movie?.Title ?? "Unknown Movie",
                CinemaName = s.Hall?.Cinema?.Name ?? "Unknown Cinema",
                HallName = s.Hall?.Name ?? "Unknown Hall",
                StartTime = s.StartTime,
                EndTime = s.EndTime,
                BasePrice = s.BasePrice,
                Status = s.Status
            };

            return Ok(showtimeDTO);
        }

        // --- ADMIN APIs ---

        // POST: api/showtimes
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ShowtimeReadDTO>> PostShowtime([FromBody] ShowtimeCreateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (model.StartTime >= model.EndTime)
            {
                return BadRequest(new { Message = "StartTime must be before EndTime." });
            }

            // Logic kiểm tra trùng lịch (Overlap)
            bool isOverlap = await _context.Showtimes.AnyAsync(s =>
                s.HallId == model.HallId &&
                ((model.StartTime >= s.StartTime && model.StartTime < s.EndTime) || 
                 (model.EndTime > s.StartTime && model.EndTime <= s.EndTime) || 
                 (model.StartTime <= s.StartTime && model.EndTime >= s.EndTime))
            );

            if (isOverlap)
            {
                return BadRequest(new { Message = "This showtime overlaps with an existing showtime in the same hall." });
            }

            var showtime = new Showtime
            {
                MovieId = model.MovieId,
                HallId = model.HallId,
                StartTime = model.StartTime,
                EndTime = model.EndTime,
                BasePrice = model.BasePrice,
                Status = "Scheduled"
            };

            _context.Showtimes.Add(showtime);
            await _context.SaveChangesAsync();

            // Tự động sinh ra các ghế cho suất chiếu này từ danh sách ghế của rạp (Hall)
            var seatsInHall = await _context.Seats.Where(seat => seat.HallId == model.HallId).ToListAsync();
            
            var showtimeSeats = seatsInHall.Select(seat => new ShowtimeSeat
            {
                ShowtimeId = showtime.Id,
                SeatId = seat.Id,
                Status = "Available",
                RowVersion = Guid.NewGuid().ToByteArray() // Placeholder for concurrency token
            }).ToList();

            if (showtimeSeats.Any())
            {
                _context.ShowtimeSeats.AddRange(showtimeSeats);
                await _context.SaveChangesAsync();
            }

            // Fetch to return
            var createdShowtime = await _context.Showtimes
                .Include(s => s.Movie)
                .Include(s => s.Hall)
                    .ThenInclude(h => h.Cinema)
                .FirstOrDefaultAsync(s => s.Id == showtime.Id);

            var createdDTO = new ShowtimeReadDTO
            {
                Id = createdShowtime!.Id,
                MovieTitle = createdShowtime.Movie?.Title ?? "Unknown Movie",
                CinemaName = createdShowtime.Hall?.Cinema?.Name ?? "Unknown Cinema",
                HallName = createdShowtime.Hall?.Name ?? "Unknown Hall",
                StartTime = createdShowtime.StartTime,
                EndTime = createdShowtime.EndTime,
                BasePrice = createdShowtime.BasePrice,
                Status = createdShowtime.Status
            };

            return CreatedAtAction(nameof(GetShowtime), new { id = showtime.Id }, createdDTO);
        }

        // DELETE: api/showtimes/5
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShowtime(int id)
        {
            var showtime = await _context.Showtimes.FindAsync(id);
            if (showtime == null)
            {
                return NotFound(new { Message = "Showtime not found" });
            }

            _context.Showtimes.Remove(showtime);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
