namespace WebMovie.Models
{
    public class BookingCombo
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int ComboId { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtBooking { get; set; }

        // Navigation Properties 
        public virtual Booking Booking { get; set; } = null!; 
        public virtual Combo Combo { get; set; } = null!; 
    }
}
