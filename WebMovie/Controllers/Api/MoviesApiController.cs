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
    [Route("api/movies")]
    public class MoviesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MoviesApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        // GET: api/movies
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MovieReadDTO>>> GetMovies()
        {
            var movies = await _context.Movies.ToListAsync();
            
            var movieDTOs = movies.Select(m => new MovieReadDTO
            {
                Id = m.Id,
                Title = m.Title,
                Description = m.Description,
                DurationMinutes = m.DurationMinutes,
                Director = m.Director,
                Actors = m.Actors,
                ReleaseDate = m.ReleaseDate,
                Genre = m.Genre,
                PosterUrl = m.PosterUrl,
                TrailerUrl = m.TrailerUrl,
                Status = m.Status,
                AgeRating = m.AgeRating
            }).ToList();

            return Ok(movieDTOs);
        }

        // GET: api/movies/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MovieReadDTO>> GetMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound(new { Message = "Movie not found" });
            }

            var movieDTO = new MovieReadDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                DurationMinutes = movie.DurationMinutes,
                Director = movie.Director,
                Actors = movie.Actors,
                ReleaseDate = movie.ReleaseDate,
                Genre = movie.Genre,
                PosterUrl = movie.PosterUrl,
                TrailerUrl = movie.TrailerUrl,
                Status = movie.Status,
                AgeRating = movie.AgeRating
            };

            return Ok(movieDTO);
        }

        // --- ADMIN APIs ---

        // POST: api/movies
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<MovieReadDTO>> PostMovie([FromBody] MovieCreateUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var movie = new Movie
            {
                Title = model.Title,
                Description = model.Description,
                DurationMinutes = model.DurationMinutes,
                Director = model.Director,
                Actors = model.Actors,
                ReleaseDate = model.ReleaseDate,
                Genre = model.Genre,
                PosterUrl = model.PosterUrl,
                TrailerUrl = model.TrailerUrl,
                Status = model.Status,
                AgeRating = model.AgeRating,
                CreatedAt = DateTime.UtcNow
            };

            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();

            var createdDTO = new MovieReadDTO
            {
                Id = movie.Id,
                Title = movie.Title,
                Description = movie.Description,
                DurationMinutes = movie.DurationMinutes,
                Director = movie.Director,
                Actors = movie.Actors,
                ReleaseDate = movie.ReleaseDate,
                Genre = movie.Genre,
                PosterUrl = movie.PosterUrl,
                TrailerUrl = movie.TrailerUrl,
                Status = movie.Status,
                AgeRating = movie.AgeRating
            };

            return CreatedAtAction(nameof(GetMovie), new { id = movie.Id }, createdDTO);
        }

        // PUT: api/movies/5
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutMovie(int id, [FromBody] MovieCreateUpdateDTO model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var movie = await _context.Movies.FindAsync(id);

            if (movie == null)
            {
                return NotFound(new { Message = "Movie not found" });
            }

            movie.Title = model.Title;
            movie.Description = model.Description;
            movie.DurationMinutes = model.DurationMinutes;
            movie.Director = model.Director;
            movie.Actors = model.Actors;
            movie.ReleaseDate = model.ReleaseDate;
            movie.Genre = model.Genre;
            movie.PosterUrl = model.PosterUrl;
            movie.TrailerUrl = model.TrailerUrl;
            movie.Status = model.Status;
            movie.AgeRating = model.AgeRating;

            _context.Entry(movie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MovieExists(id))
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

        // DELETE: api/movies/5
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMovie(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound(new { Message = "Movie not found" });
            }

            _context.Movies.Remove(movie);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }
    }
}
