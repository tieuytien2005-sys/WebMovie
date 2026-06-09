using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Seat
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        [StringLength(5)]
        public string Row { get; set; } = null!; 
        public int Number { get; set; }
        [StringLength(20)]
        public string SeatType { get; set; } = null!; // Standard | VIP | Sweetbox 
        public decimal SurchargeAmount { get; set; }

        // Bổ sung tọa độ render sơ đồ ghế
        public int RowIndex { get; set; }
        public int ColumnIndex { get; set; }

        public virtual Hall Hall { get; set; } = null!;
        public virtual ICollection<ShowtimeSeat> ShowtimeSeats { get; set; } = new List<ShowtimeSeat>(); 
    }
}
