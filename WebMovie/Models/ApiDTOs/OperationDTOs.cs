using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models.ApiDTOs
{
    // --- SHOWTIME DTOs ---

    public class ShowtimeReadDTO
    {
        public int Id { get; set; }
        public string MovieTitle { get; set; } = null!;
        public string CinemaName { get; set; } = null!;
        public string HallName { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BasePrice { get; set; }
        public string Status { get; set; } = null!;
    }

    public class ShowtimeCreateDTO
    {
        [Required]
        public int MovieId { get; set; }
        [Required]
        public int CinemaId { get; set; }
        [Required]
        public int HallId { get; set; }
        [Required]
        public DateTime StartTime { get; set; }
        [Required]
        public DateTime EndTime { get; set; }
        [Required]
        public decimal BasePrice { get; set; }
    }

    // --- SEAT DTOs ---

    public class SeatReadDTO
    {
        public int Id { get; set; }
        public string SeatNumber { get; set; } = null!;
        public string SeatType { get; set; } = null!;
        public decimal Price { get; set; }
        public string Status { get; set; } = null!;
    }

    public class SeatCreateDTO
    {
        [Required]
        public int HallId { get; set; }
        [Required]
        public string SeatNumber { get; set; } = null!; // VD: "A1"
        [Required]
        public string SeatType { get; set; } = "Standard";
        public decimal SurchargeAmount { get; set; }
        public int RowIndex { get; set; }
        public int ColumnIndex { get; set; }
    }
}
