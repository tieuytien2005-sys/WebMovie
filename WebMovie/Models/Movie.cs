using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Movie
    {
        public int Id { get; set; }
        [StringLength(200)]
        public string Title { get; set; } = null!; 
        public string? Description { get; set; }
        [StringLength(100)]
        public string? Genre { get; set; }
        [StringLength(100)]
        public string? Director { get; set; }
        [StringLength(300)]
        public string? Actors { get; set; } 
        public int DurationMinutes { get; set; }
        [StringLength(500)]
        public string? PosterUrl { get; set; }
        [StringLength(500)]
        public string? TrailerUrl { get; set; }
        public int AgeRating { get; set; } 
        [StringLength(20)]
        public string Status { get; set; } = null!; // NowShowing | ComingSoon | Hidden 
        public DateTime ReleaseDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow; 
        public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>(); 
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>(); 
    }
}
