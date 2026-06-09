using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class ShowtimeSeat
    {
        public int Id { get; set; }
        public int ShowtimeId { get; set; }
        public int SeatId { get; set; }
        [StringLength(20)]
        public string Status { get; set; } = null!; // Available | Held | Booked 
        public string? HeldByUserId { get; set; }
        public DateTime? HeldUntil { get; set; }

        // Bổ sung để giải phóng ghế nhanh và chống trùng đặt ghế (Concurrency)
        public int? BookingId { get; set; }
        public byte[] RowVersion { get; set; } = null!;

        public virtual Showtime Showtime { get; set; } = null!; 
        public virtual Seat Seat { get; set; } = null!; 
        public virtual AspNetUser? HeldByUser { get; set; }
        public virtual Booking? Booking { get; set; }
        public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}
