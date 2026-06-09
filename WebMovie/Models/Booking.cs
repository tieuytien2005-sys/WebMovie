using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Booking
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!; 
        public int ShowtimeId { get; set; }
        public DateTime BookedAt { get; set; } = DateTime.UtcNow; 
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }
        [StringLength(20)]
        public string Status { get; set; } = null!; // Pending | Paid | Cancelled | Expired 
        [StringLength(20)]
        public string? TicketCode { get; set; }
        [StringLength(500)]
        public string? QRCodeUrl { get; set; }
        public bool IsUsed { get; set; }
        public DateTime? CheckInAt { get; set; }
        public string? CheckInByStaffId { get; set; }

        // Navigation Properties 
        public virtual AspNetUser Customer { get; set; } = null!; 
        public virtual Showtime Showtime { get; set; } = null!; 
        public virtual AspNetUser? Staff { get; set; }
        public virtual Payment? Payment { get; set; }
        public virtual ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>(); 
        public virtual ICollection<BookingCombo> BookingCombos { get; set; } = new List<BookingCombo>(); 
        public virtual ICollection<BookingPromotion> BookingPromotions { get; set; } = new List<BookingPromotion>();
        public virtual ICollection<ShowtimeSeat> ShowtimeSeats { get; set; } = new List<ShowtimeSeat>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}
