namespace WebMovie.Models
{
    public class BookingSeat
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int ShowtimeSeatId { get; set; }
        public decimal PriceAtBooking { get; set; }

        // Navigation Properties 
        public virtual Booking Booking { get; set; } = null!; 
        public virtual ShowtimeSeat ShowtimeSeat { get; set; } = null!; 
    }
}
