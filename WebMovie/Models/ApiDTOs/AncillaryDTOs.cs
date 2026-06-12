using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models.ApiDTOs
{
    // --- COMBO DTOs ---

    public class ComboReadDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public string? ImageUrl { get; set; }
    }

    public class ComboCreateUpdateDTO
    {
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = null!;
        
        [StringLength(200)]
        public string? Description { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        
        [StringLength(500)]
        public string? ImageUrl { get; set; }
        
        public bool IsAvailable { get; set; } = true;
    }

    // --- PROMOTION DTOs ---

    public class PromotionReadDTO
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string? Description { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal MaxDiscountAmount { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class PromotionCreateUpdateDTO
    {
        [Required]
        [StringLength(30)]
        public string Code { get; set; } = null!;
        
        [StringLength(200)]
        public string? Description { get; set; }
        
        [Required]
        [Range(0, 100)]
        public decimal DiscountPercent { get; set; }
        
        [Required]
        [Range(0, double.MaxValue)]
        public decimal MaxDiscountAmount { get; set; }
        
        [Required]
        public DateTime StartDate { get; set; }
        
        [Required]
        public DateTime ExpiryDate { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}
