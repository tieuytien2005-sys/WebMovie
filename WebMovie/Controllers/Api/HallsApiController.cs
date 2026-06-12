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
    [Route("api/halls")]
    public class HallsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HallsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        // GET: api/halls
        [HttpGet]
        public async Task<ActionResult<IEnumerable<HallReadDTO>>> GetHalls([FromQuery] int? cinemaId)
        {
            var query = _context.Halls.Include(h => h.Cinema).AsQueryable();

            if (cinemaId.HasValue)
            {
                query = query.Where(h => h.CinemaId == cinemaId.Value);
            }

            var halls = await query.ToListAsync();

            var hallDTOs = halls.Select(h => new HallReadDTO
            {
                Id = h.Id,
                CinemaId = h.CinemaId,
                CinemaName = h.Cinema?.Name ?? "Unknown Cinema",
                Name = h.Name,
                TotalRows = h.TotalRows,
                SeatsPerRow = h.SeatsPerRow,
                HallType = h.HallType
            }).ToList();

            return Ok(hallDTOs);
        }

        // GET: api/halls/5
        [HttpGet("{id}")]
        public async Task<ActionResult<HallReadDTO>> GetHall(int id)
        {
            var hall = await _context.Halls
                .Include(h => h.Cinema)
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hall == null)
            {
                return NotFound(new { Message = "Hall not found" });
            }

            var hallDTO = new HallReadDTO
            {
                Id = hall.Id,
                CinemaId = hall.CinemaId,
                CinemaName = hall.Cinema?.Name ?? "Unknown Cinema",
                Name = hall.Name,
                TotalRows = hall.TotalRows,
                SeatsPerRow = hall.SeatsPerRow,
                HallType = hall.HallType
            };

            return Ok(hallDTO);
        }

        // --- ADMIN APIs ---

        // POST: api/halls
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<HallReadDTO>> PostHall([FromBody] HallCreateUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Kiểm tra rạp chiếu có tồn tại không
            if (!await _context.Cinemas.AnyAsync(c => c.Id == model.CinemaId))
            {
                return BadRequest(new { Message = $"Cinema with ID {model.CinemaId} not found." });
            }

            var hall = new Hall
            {
                CinemaId = model.CinemaId,
                Name = model.Name,
                TotalRows = model.TotalRows,
                SeatsPerRow = model.SeatsPerRow,
                HallType = model.HallType
            };

            _context.Halls.Add(hall);
            await _context.SaveChangesAsync();

            // Lấy lại dữ liệu có Include CinemaName
            var createdHall = await _context.Halls
                .Include(h => h.Cinema)
                .FirstOrDefaultAsync(h => h.Id == hall.Id);

            var createdDTO = new HallReadDTO
            {
                Id = createdHall!.Id,
                CinemaId = createdHall.CinemaId,
                CinemaName = createdHall.Cinema?.Name ?? "Unknown Cinema",
                Name = createdHall.Name,
                TotalRows = createdHall.TotalRows,
                SeatsPerRow = createdHall.SeatsPerRow,
                HallType = createdHall.HallType
            };

            return CreatedAtAction(nameof(GetHall), new { id = hall.Id }, createdDTO);
        }

        // PUT: api/halls/5
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutHall(int id, [FromBody] HallCreateUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var hall = await _context.Halls.FindAsync(id);
            if (hall == null)
            {
                return NotFound(new { Message = "Hall not found" });
            }

            if (hall.CinemaId != model.CinemaId)
            {
                if (!await _context.Cinemas.AnyAsync(c => c.Id == model.CinemaId))
                {
                    return BadRequest(new { Message = $"Cinema with ID {model.CinemaId} not found." });
                }
            }

            hall.Name = model.Name;
            hall.CinemaId = model.CinemaId;
            hall.TotalRows = model.TotalRows;
            hall.SeatsPerRow = model.SeatsPerRow;
            hall.HallType = model.HallType;

            _context.Entry(hall).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!HallExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/halls/5
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteHall(int id)
        {
            var hall = await _context.Halls.FindAsync(id);
            if (hall == null)
            {
                return NotFound(new { Message = "Hall not found" });
            }

            _context.Halls.Remove(hall);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool HallExists(int id)
        {
            return _context.Halls.Any(e => e.Id == id);
        }
    }
}
