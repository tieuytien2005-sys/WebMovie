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
    [Route("api/combos")]
    public class CombosApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CombosApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ComboReadDTO>>> GetCombos()
        {
            var combos = await _context.Combos
                .Where(c => c.IsAvailable)
                .ToListAsync();

            var comboDTOs = combos.Select(c => new ComboReadDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Price = c.Price,
                ImageUrl = c.ImageUrl
            }).ToList();

            return Ok(comboDTOs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ComboReadDTO>> GetCombo(int id)
        {
            var c = await _context.Combos.FindAsync(id);

            if (c == null || !c.IsAvailable)
            {
                return NotFound(new { Message = "Combo not found or unavailable." });
            }

            var dto = new ComboReadDTO
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                Price = c.Price,
                ImageUrl = c.ImageUrl
            };

            return Ok(dto);
        }

        // --- ADMIN APIs ---

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<ComboReadDTO>> PostCombo([FromBody] ComboCreateUpdateDTO model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var combo = new Combo
            {
                Name = model.Name,
                Description = model.Description,
                Price = model.Price,
                ImageUrl = model.ImageUrl,
                IsAvailable = model.IsAvailable
            };

            _context.Combos.Add(combo);
            await _context.SaveChangesAsync();

            var createdDTO = new ComboReadDTO
            {
                Id = combo.Id,
                Name = combo.Name,
                Description = combo.Description,
                Price = combo.Price,
                ImageUrl = combo.ImageUrl
            };

            return CreatedAtAction(nameof(GetCombo), new { id = combo.Id }, createdDTO);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCombo(int id, [FromBody] ComboCreateUpdateDTO model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var combo = await _context.Combos.FindAsync(id);
            if (combo == null) return NotFound(new { Message = "Combo not found" });

            combo.Name = model.Name;
            combo.Description = model.Description;
            combo.Price = model.Price;
            combo.ImageUrl = model.ImageUrl;
            combo.IsAvailable = model.IsAvailable;

            _context.Entry(combo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCombo(int id)
        {
            var combo = await _context.Combos.FindAsync(id);
            if (combo == null) return NotFound(new { Message = "Combo not found" });

            // Xóa mềm để không ảnh hưởng dữ liệu cũ
            combo.IsAvailable = false;
            _context.Entry(combo).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
