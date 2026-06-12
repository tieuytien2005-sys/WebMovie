using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models.ApiDTOs
{
    public class HallReadDTO
    {
        public int Id { get; set; }
        public int CinemaId { get; set; }
        public string CinemaName { get; set; } = null!;
        public string Name { get; set; } = null!;
        public int TotalRows { get; set; }
        public int SeatsPerRow { get; set; }
        public string HallType { get; set; } = null!;
    }

    public class HallCreateUpdateDTO
    {
        [Required(ErrorMessage = "CinemaId is required")]
        public int CinemaId { get; set; }

        [Required(ErrorMessage = "Hall Name is required")]
        [StringLength(50)]
        public string Name { get; set; } = null!;

        [Required]
        [Range(1, 50, ErrorMessage = "TotalRows must be between 1 and 50")]
        public int TotalRows { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "SeatsPerRow must be between 1 and 100")]
        public int SeatsPerRow { get; set; }

        [Required]
        [StringLength(30)]
        public string HallType { get; set; } = "Standard";
    }
}
