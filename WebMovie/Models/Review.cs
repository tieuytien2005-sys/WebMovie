using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!; 
        public int MovieId { get; set; }
        public int? BookingId { get; set; } // Cho phép null để giải quyết vòng lặp Cascade 
        public int Rating { get; set; }
        [StringLength(1000)]
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public bool IsVisible { get; set; } = true; 

        // Navigation Properties 
        public virtual AspNetUser User { get; set; } = null!; 
        public virtual Movie Movie { get; set; } = null!; 
        public virtual Booking? Booking { get; set; }
    }
}
