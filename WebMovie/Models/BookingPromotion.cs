namespace WebMovie.Models
{
    public class BookingPromotion
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        public int PromotionId { get; set; }
        public decimal DiscountApplied { get; set; }

        // Navigation Properties 
        public virtual Booking Booking { get; set; } = null!; 
        public virtual Promotion Promotion { get; set; } = null!; 
    }
}
