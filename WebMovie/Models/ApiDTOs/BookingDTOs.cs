using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models.ApiDTOs
{
    public class ComboRequestDTO
    {
        [Required]
        public int ComboId { get; set; }
        
        [Required]
        [Range(1, 100)]
        public int Quantity { get; set; }
    }

    public class BookingRequestDTO
    {
        [Required]
        public int ShowtimeId { get; set; }

        [Required]
        [MinLength(1, ErrorMessage = "At least one seat must be selected")]
        public List<int> ShowtimeSeatIds { get; set; } = new List<int>();

        public List<ComboRequestDTO>? Combos { get; set; }

        [StringLength(30)]
        public string? PromotionCode { get; set; }
    }

    public class BookingResponseDTO
    {
        public int BookingId { get; set; }
        public decimal SubTotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; } = null!;
    }

    public class MyBookingReadDTO
    {
        public int BookingId { get; set; }
        public string MovieTitle { get; set; } = null!;
        public string CinemaName { get; set; } = null!;
        public string HallName { get; set; } = null!;
        public DateTime StartTime { get; set; }
        public string Status { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public string? TicketCode { get; set; }
        public DateTime BookedAt { get; set; }
    }
}
