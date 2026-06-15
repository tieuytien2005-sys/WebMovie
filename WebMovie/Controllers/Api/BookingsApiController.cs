using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebMovie.Data;
using WebMovie.Models;
using WebMovie.Models.ApiDTOs;

namespace WebMovie.Controllers.Api
{
    [ApiController]
    [Route("api/bookings")]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    public class BookingsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public BookingsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- TẠO ĐƠN VÉ ---

        [HttpPost]
        public async Task<ActionResult<BookingResponseDTO>> PostBooking([FromBody] BookingRequestDTO model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null || !int.TryParse(userIdStr, out int userId)) return Unauthorized();

            // Khởi tạo Transaction
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Kiểm tra Suất chiếu
                var showtime = await _context.Showtimes.FindAsync(model.ShowtimeId);
                if (showtime == null) return BadRequest(new { Message = "Showtime not found." });

                // 2. Kiểm tra và Khóa Ghế
                var showtimeSeats = await _context.ShowtimeSeats
                    .Include(ss => ss.Seat)
                    .Where(ss => model.ShowtimeSeatIds.Contains(ss.Id) && ss.ShowtimeId == model.ShowtimeId)
                    .ToListAsync();

                if (showtimeSeats.Count != model.ShowtimeSeatIds.Count)
                {
                    return BadRequest(new { Message = "Invalid seat selection." });
                }

                decimal seatTotal = 0;
                foreach (var ss in showtimeSeats)
                {
                    if (ss.Status != "Available")
                    {
                        return BadRequest(new { Message = "Một số ghế đã có người đặt, vui lòng chọn lại." });
                    }
                    // Chuyển sang Giữ chỗ
                    ss.Status = "Held";
                    ss.HeldByUserId = userId;
                    ss.HeldUntil = DateTime.UtcNow.AddMinutes(10); // Giữ trong 10 phút

                    seatTotal += showtime.BasePrice + ss.Seat.SurchargeAmount;
                }

                // 3. Tính tiền Combos
                decimal comboTotal = 0;
                var bookingCombos = new List<BookingCombo>();
                if (model.Combos != null && model.Combos.Any())
                {
                    var comboIds = model.Combos.Select(c => c.ComboId).ToList();
                    var dbCombos = await _context.Combos.Where(c => comboIds.Contains(c.Id)).ToDictionaryAsync(c => c.Id);

                    foreach (var cReq in model.Combos)
                    {
                        if (dbCombos.TryGetValue(cReq.ComboId, out var dbCombo))
                        {
                            if (!dbCombo.IsAvailable) return BadRequest(new { Message = $"Combo '{dbCombo.Name}' is unavailable." });
                            
                            comboTotal += dbCombo.Price * cReq.Quantity;
                            bookingCombos.Add(new BookingCombo
                            {
                                ComboId = dbCombo.Id,
                                Quantity = cReq.Quantity,
                                PriceAtBooking = dbCombo.Price
                            });
                        }
                        else
                        {
                            return BadRequest(new { Message = $"Combo with ID {cReq.ComboId} not found." });
                        }
                    }
                }

                decimal subTotal = seatTotal + comboTotal;
                decimal discountAmount = 0;
                Promotion? appliedPromotion = null;

                // 4. Xử lý Mã Khuyến Mãi
                if (!string.IsNullOrWhiteSpace(model.PromotionCode))
                {
                    appliedPromotion = await _context.Promotions
                        .FirstOrDefaultAsync(p => p.Code.ToUpper() == model.PromotionCode.ToUpper() && p.IsActive);

                    if (appliedPromotion == null || appliedPromotion.ExpiryDate < DateTime.UtcNow || appliedPromotion.UsedCount >= appliedPromotion.MaxUses)
                    {
                        return BadRequest(new { Message = "Mã khuyến mãi không hợp lệ hoặc đã hết hạn." });
                    }

                    discountAmount = subTotal * (appliedPromotion.DiscountPercent / 100);
                    if (discountAmount > appliedPromotion.MaxDiscountAmount)
                    {
                        discountAmount = appliedPromotion.MaxDiscountAmount;
                    }

                    appliedPromotion.UsedCount += 1;
                    _context.Entry(appliedPromotion).State = EntityState.Modified;
                }

                decimal totalPrice = subTotal - discountAmount;
                if (totalPrice < 0) totalPrice = 0;

                // 5. Tạo Đơn hàng (Pending)
                var booking = new Booking
                {
                    UserId = userId,
                    ShowtimeId = showtime.Id,
                    SubTotal = subTotal,
                    DiscountAmount = discountAmount,
                    TotalPrice = totalPrice,
                    Status = "Pending",
                    BookedAt = DateTime.UtcNow
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync(); // Sinh ra booking.Id

                // Liên kết các ghế đã Held vào Booking
                foreach (var ss in showtimeSeats)
                {
                    ss.BookingId = booking.Id;
                    _context.Entry(ss).State = EntityState.Modified;

                    _context.BookingSeats.Add(new BookingSeat
                    {
                        BookingId = booking.Id,
                        ShowtimeSeatId = ss.Id,
                        PriceAtBooking = showtime.BasePrice + ss.Seat.SurchargeAmount
                    });
                }

                // Liên kết Combos
                foreach (var bc in bookingCombos)
                {
                    bc.BookingId = booking.Id;
                    _context.BookingCombos.Add(bc);
                }

                // Liên kết Promotion
                if (appliedPromotion != null)
                {
                    _context.BookingPromotions.Add(new BookingPromotion
                    {
                        BookingId = booking.Id,
                        PromotionId = appliedPromotion.Id,
                        DiscountApplied = discountAmount
                    });
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync(); // Xác nhận giao dịch

                var responseDTO = new BookingResponseDTO
                {
                    BookingId = booking.Id,
                    SubTotal = booking.SubTotal,
                    DiscountAmount = booking.DiscountAmount,
                    TotalPrice = booking.TotalPrice,
                    BookingDate = booking.BookedAt,
                    Status = booking.Status
                };

                return CreatedAtAction(nameof(PostBooking), new { id = booking.Id }, responseDTO);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Lỗi xử lý đặt vé. Đã hoàn tác.", Error = ex.Message });
            }
        }

        // --- THANH TOÁN ---

        [HttpPost("{id}/pay")]
        public async Task<IActionResult> PayBooking(int id)
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null || !int.TryParse(userIdStr, out int userId)) return Unauthorized();

            // Tìm Booking
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
            if (booking == null) return NotFound(new { Message = "Booking not found." });

            if (booking.Status != "Pending")
            {
                return BadRequest(new { Message = $"Cannot pay for a booking with status '{booking.Status}'." });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Cập nhật trạng thái Booking
                booking.Status = "Paid";
                // Sinh mã vé giả lập
                booking.TicketCode = Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper(); 

                _context.Entry(booking).State = EntityState.Modified;

                // Lấy tất cả ShowtimeSeats thuộc booking này và chốt trạng thái Booked
                var showtimeSeats = await _context.ShowtimeSeats
                    .Where(ss => ss.BookingId == booking.Id)
                    .ToListAsync();

                foreach (var ss in showtimeSeats)
                {
                    ss.Status = "Booked"; // Chốt đơn
                    _context.Entry(ss).State = EntityState.Modified;
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new { Message = "Thanh toán thành công.", TicketCode = booking.TicketCode });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { Message = "Lỗi xử lý thanh toán. Đã hoàn tác.", Error = ex.Message });
            }
        }

        // --- LỊCH SỬ ĐẶT VÉ ---

        [HttpGet("my-bookings")]
        public async Task<ActionResult<IEnumerable<MyBookingReadDTO>>> GetMyBookings()
        {
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userIdStr == null || !int.TryParse(userIdStr, out int userId)) return Unauthorized();

            var bookings = await _context.Bookings
                .Include(b => b.Showtime)
                    .ThenInclude(s => s.Movie)
                .Include(b => b.Showtime)
                    .ThenInclude(s => s.Hall)
                        .ThenInclude(h => h.Cinema)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookedAt)
                .ToListAsync();

            var dtos = bookings.Select(b => new MyBookingReadDTO
            {
                BookingId = b.Id,
                MovieTitle = b.Showtime?.Movie?.Title ?? "N/A",
                CinemaName = b.Showtime?.Hall?.Cinema?.Name ?? "N/A",
                HallName = b.Showtime?.Hall?.Name ?? "N/A",
                StartTime = b.Showtime?.StartTime ?? DateTime.MinValue,
                Status = b.Status,
                TotalPrice = b.TotalPrice,
                TicketCode = b.TicketCode,
                BookedAt = b.BookedAt
            }).ToList();

            return Ok(dtos);
        }
    }
}
