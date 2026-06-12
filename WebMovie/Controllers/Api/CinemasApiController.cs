using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebMovie.Data;
using WebMovie.Models;
using WebMovie.Models.ApiDTOs;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace WebMovie.Controllers.Api
{
    [ApiController]
    [Route("api/cinemas")]
    public class CinemasApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CinemasApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        // GET: api/cinemas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CinemaReadDTO>>> GetCinemas()
        {
            var cinemas = await _context.Cinemas.ToListAsync();
            
            var cinemaDTOs = cinemas.Select(c => new CinemaReadDTO
            {
                Id = c.Id,
                Name = c.Name,
                Address = c.Address,
                City = c.City,
                Phone = c.Phone
            }).ToList();

            return Ok(cinemaDTOs);
        }

        // GET: api/cinemas/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CinemaReadDTO>> GetCinema(int id)
        {
            var cinema = await _context.Cinemas.FindAsync(id);

            if (cinema == null)
            {
                return NotFound(new { Message = "Cinema not found" });
            }

            var cinemaDTO = new CinemaReadDTO
            {
                Id = cinema.Id,
                Name = cinema.Name,
                Address = cinema.Address,
                City = cinema.City,
                Phone = cinema.Phone
            };

            return Ok(cinemaDTO);
        }

        // --- ADMIN APIs ---

        // POST: api/cinemas
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<CinemaReadDTO>> PostCinema([FromBody] CinemaCreateUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cinema = new Cinema
            {
                Name = model.Name,
                Address = model.Address,
                City = model.City,
                Phone = model.Phone
            };

            _context.Cinemas.Add(cinema);
            await _context.SaveChangesAsync();

            var createdDTO = new CinemaReadDTO
            {
                Id = cinema.Id,
                Name = cinema.Name,
                Address = cinema.Address,
                City = cinema.City,
                Phone = cinema.Phone
            };

            return CreatedAtAction(nameof(GetCinema), new { id = cinema.Id }, createdDTO);
        }

        // PUT: api/cinemas/5
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCinema(int id, [FromBody] CinemaCreateUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var cinema = await _context.Cinemas.FindAsync(id);

            if (cinema == null)
            {
                return NotFound(new { Message = "Cinema not found" });
            }

            cinema.Name = model.Name;
            cinema.Address = model.Address;
            cinema.City = model.City;
            cinema.Phone = model.Phone;

            _context.Entry(cinema).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CinemaExists(id))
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

        // DELETE: api/cinemas/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCinema(int id)
        {
            var cinema = await _context.Cinemas.FindAsync(id);
            if (cinema == null)
            {
                return NotFound(new { Message = "Cinema not found" });
            }

            _context.Cinemas.Remove(cinema);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CinemaExists(int id)
        {
            return _context.Cinemas.Any(e => e.Id == id);
        }
    }
}
