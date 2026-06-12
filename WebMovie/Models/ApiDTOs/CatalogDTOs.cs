using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models.ApiDTOs
{
    // --- MOVIE DTOs ---

    public class MovieReadDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int DurationMinutes { get; set; }
        public string? Director { get; set; }
        public string? Actors { get; set; }
        public DateTime ReleaseDate { get; set; }
        public string? Genre { get; set; }
        public string? PosterUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public string Status { get; set; } = null!;
        public int AgeRating { get; set; }
    }

    public class MovieCreateUpdateDTO
    {
        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        public string Title { get; set; } = null!;
        
        public string? Description { get; set; }
        
        [StringLength(100)]
        public string? Genre { get; set; }
        
        [StringLength(100)]
        public string? Director { get; set; }
        
        [StringLength(300)]
        public string? Actors { get; set; }
        
        [Required]
        public int DurationMinutes { get; set; }
        
        [StringLength(500)]
        public string? PosterUrl { get; set; }
        
        [StringLength(500)]
        public string? TrailerUrl { get; set; }
        
        public int AgeRating { get; set; }
        
        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "NowShowing";
        
        [Required]
        public DateTime ReleaseDate { get; set; }
    }

    // --- CINEMA DTOs ---

    public class CinemaReadDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string City { get; set; } = null!;
        public string? Phone { get; set; }
    }

    public class CinemaCreateUpdateDTO
    {
        [Required]
        [StringLength(150)]
        public string Name { get; set; } = null!;
        
        [Required]
        [StringLength(300)]
        public string Address { get; set; } = null!;
        
        [Required]
        [StringLength(100)]
        public string City { get; set; } = null!;
        
        [StringLength(20)]
        public string? Phone { get; set; }
    }
}
