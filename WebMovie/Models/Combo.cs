using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Combo
    {
        public int Id { get; set; }
        [StringLength(100)]
        public string Name { get; set; } = null!; 
        [StringLength(200)]
        public string? Description { get; set; }
        public decimal Price { get; set; }
        [StringLength(500)]
        public string? ImageUrl { get; set; }
        public bool IsAvailable { get; set; } = true; 
        // Navigation Properties 
        public virtual ICollection<BookingCombo> BookingCombos { get; set; } = new List<BookingCombo>(); 
    }
}
