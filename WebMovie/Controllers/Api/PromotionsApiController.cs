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
    [Route("api/promotions")]
    public class PromotionsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PromotionsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- PUBLIC APIs ---

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<PromotionReadDTO>>> GetActivePromotions()
        {
            var promotions = await _context.Promotions
                .Where(p => p.IsActive && p.ExpiryDate >= DateTime.UtcNow)
                .ToListAsync();

            var dtos = promotions.Select(p => new PromotionReadDTO
            {
                Id = p.Id,
                Code = p.Code,
                Description = p.Description,
                DiscountPercent = p.DiscountPercent,
                MaxDiscountAmount = p.MaxDiscountAmount,
                StartDate = p.StartDate,
                ExpiryDate = p.ExpiryDate,
                IsActive = p.IsActive
            }).ToList();

            return Ok(dtos);
        }

        [HttpGet("check")]
        public async Task<ActionResult<PromotionReadDTO>> CheckPromotionCode([FromQuery] string code)
        {
            if (string.IsNullOrWhiteSpace(code)) return BadRequest(new { Message = "Code is required" });

            var p = await _context.Promotions
                .FirstOrDefaultAsync(x => x.Code.ToUpper() == code.ToUpper());

            if (p == null) return BadRequest(new { Message = "Mã khuyến mãi không tồn tại." });
            if (!p.IsActive) return BadRequest(new { Message = "Mã khuyến mãi đã bị vô hiệu hóa." });
            if (p.ExpiryDate < DateTime.UtcNow) return BadRequest(new { Message = "Mã khuyến mãi đã hết hạn." });
            if (p.UsedCount >= p.MaxUses) return BadRequest(new { Message = "Mã khuyến mãi đã hết lượt sử dụng." });

            var dto = new PromotionReadDTO
            {
                Id = p.Id,
                Code = p.Code,
                Description = p.Description,
                DiscountPercent = p.DiscountPercent,
                MaxDiscountAmount = p.MaxDiscountAmount,
                StartDate = p.StartDate,
                ExpiryDate = p.ExpiryDate,
                IsActive = p.IsActive
            };

            return Ok(dto);
        }

        // --- ADMIN APIs ---

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<PromotionReadDTO>> PostPromotion([FromBody] PromotionCreateUpdateDTO model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // Kiểm tra trùng Code
            if (await _context.Promotions.AnyAsync(x => x.Code.ToUpper() == model.Code.ToUpper()))
            {
                return BadRequest(new { Message = "Mã (Code) này đã tồn tại." });
            }

            var promotion = new Promotion
            {
                Code = model.Code.ToUpper(),
                Description = model.Description,
                DiscountPercent = model.DiscountPercent,
                MaxDiscountAmount = model.MaxDiscountAmount,
                StartDate = model.StartDate,
                ExpiryDate = model.ExpiryDate,
                IsActive = model.IsActive,
                MaxUses = 100, // Mặc định
                UsedCount = 0
            };

            _context.Promotions.Add(promotion);
            await _context.SaveChangesAsync();

            var createdDTO = new PromotionReadDTO
            {
                Id = promotion.Id,
                Code = promotion.Code,
                Description = promotion.Description,
                DiscountPercent = promotion.DiscountPercent,
                MaxDiscountAmount = promotion.MaxDiscountAmount,
                StartDate = promotion.StartDate,
                ExpiryDate = promotion.ExpiryDate,
                IsActive = promotion.IsActive
            };

            return CreatedAtAction(nameof(CheckPromotionCode), new { code = promotion.Code }, createdDTO);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPromotion(int id, [FromBody] PromotionCreateUpdateDTO model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null) return NotFound(new { Message = "Promotion not found" });

            // Kiểm tra trùng Code nếu Code bị thay đổi
            if (promotion.Code.ToUpper() != model.Code.ToUpper())
            {
                if (await _context.Promotions.AnyAsync(x => x.Code.ToUpper() == model.Code.ToUpper()))
                {
                    return BadRequest(new { Message = "Mã (Code) này đã được sử dụng." });
                }
            }

            promotion.Code = model.Code.ToUpper();
            promotion.Description = model.Description;
            promotion.DiscountPercent = model.DiscountPercent;
            promotion.MaxDiscountAmount = model.MaxDiscountAmount;
            promotion.StartDate = model.StartDate;
            promotion.ExpiryDate = model.ExpiryDate;
            promotion.IsActive = model.IsActive;

            _context.Entry(promotion).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme, Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePromotion(int id)
        {
            var promotion = await _context.Promotions.FindAsync(id);
            if (promotion == null) return NotFound(new { Message = "Promotion not found" });

            // Xóa mềm
            promotion.IsActive = false;
            _context.Entry(promotion).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
