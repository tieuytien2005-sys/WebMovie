using Microsoft.EntityFrameworkCore;
using WebMovie.Data;
using WebMovie.Models;

namespace WebMovie.BackgroundTasks
{
    public class SeatReleaseBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<SeatReleaseBackgroundService> _logger;

        public SeatReleaseBackgroundService(IServiceScopeFactory scopeFactory, ILogger<SeatReleaseBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("SeatReleaseBackgroundService is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessPendingBookingsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred executing SeatReleaseBackgroundService.");
                }

                // Chờ 1 phút rồi quét tiếp
                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }

            _logger.LogInformation("SeatReleaseBackgroundService is stopping.");
        }

        private async Task ProcessPendingBookingsAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var timeLimit = DateTime.UtcNow.AddMinutes(-1);

            // Tìm các đơn bị treo (Status = Pending) và đã quá hạn 5 phút
            var expiredBookings = await context.Bookings
                .Include(b => b.ShowtimeSeats)
                .Include(b => b.BookingPromotions)
                    .ThenInclude(bp => bp.Promotion)
                .Where(b => b.Status == "Pending" && b.BookedAt <= timeLimit)
                .AsSplitQuery()
                .ToListAsync(stoppingToken);

            if (!expiredBookings.Any()) return;

            int cancelledCount = 0;
            int seatsReleased = 0;

            foreach (var booking in expiredBookings)
            {
                using var transaction = await context.Database.BeginTransactionAsync(stoppingToken);
                try
                {
                    booking.Status = "Cancelled";
                    context.Entry(booking).State = EntityState.Modified;

                    // Nhả ghế (dùng ToList() để tránh lỗi Collection modified khi EF Core auto-update Navigation Property)
                    foreach (var seat in booking.ShowtimeSeats.ToList())
                    {
                        seat.Status = "Available";
                        seat.HeldByUserId = null;
                        seat.HeldUntil = null;
                        seat.BookingId = null;
                        context.Entry(seat).State = EntityState.Modified;
                        seatsReleased++;
                    }

                    // Hoàn lại lượt dùng mã Khuyến mãi
                    foreach (var bp in booking.BookingPromotions.ToList())
                    {
                        if (bp.Promotion != null)
                        {
                            bp.Promotion.UsedCount = Math.Max(0, bp.Promotion.UsedCount - 1);
                            context.Entry(bp.Promotion).State = EntityState.Modified;
                        }
                    }

                    await context.SaveChangesAsync(stoppingToken);
                    await transaction.CommitAsync(stoppingToken);
                    
                    cancelledCount++;
                    _logger.LogInformation("Đã tự động hủy Booking ID {BookingId} và nhả {SeatCount} ghế.", booking.Id, booking.ShowtimeSeats.Count);
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync(stoppingToken);
                    _logger.LogError(ex, "Lỗi khi tự động hủy Booking ID {BookingId}.", booking.Id);
                }
            }

            if (cancelledCount > 0)
            {
                _logger.LogInformation("Hoàn tất quét. Đã dọn dẹp {CancelledCount} đơn hàng treo và nhả tổng cộng {SeatsReleased} ghế.", cancelledCount, seatsReleased);
            }
        }
    }
}
