using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Showtime
    {
        public int Id { get; set; }
        public int MovieId { get; set; }
        public int HallId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal BasePrice { get; set; }
        [StringLength(20)]
        public string Status { get; set; } = null!; // Scheduled | OnSale | Finished | Cancelled 

        public virtual Movie Movie { get; set; } = null!;
        public virtual Hall Hall { get; set; } = null!;
        public virtual ICollection<ShowtimeSeat> ShowtimeSeats { get; set; } = new List<ShowtimeSeat>(); 
        public virtual ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
