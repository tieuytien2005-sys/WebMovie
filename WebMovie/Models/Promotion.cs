using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Promotion
    {
        public int Id { get; set; }
        [StringLength(30)]
        public string Code { get; set; } = null!; 
        [StringLength(200)]
        public string? Description { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal MaxDiscountAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int MaxUses { get; set; }
        public int UsedCount { get; set; }
        public bool IsActive { get; set; } = true; 
        public int MaxUsesPerUser { get; set; } = 1;

        // Navigation Properties 
        public virtual ICollection<BookingPromotion> BookingPromotions { get; set; } = new List<BookingPromotion>(); 
    }
}
