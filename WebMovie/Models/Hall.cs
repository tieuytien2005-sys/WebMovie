using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Hall
    {
        public int Id { get; set; }
        public int CinemaId { get; set; }
        [StringLength(50)]
        public string Name { get; set; } = null!; 
        public int TotalRows { get; set; }
        public int SeatsPerRow { get; set; }
        [StringLength(30)]
        public string HallType { get; set; } = null!; // Standard | IMAX | 4DX | VIP 
        public virtual Cinema Cinema { get; set; } = null!;
        public virtual ICollection<Seat> Seats { get; set; } = new List<Seat>(); 
        public virtual ICollection<Showtime> Showtimes { get; set; } = new List<Showtime>(); 
    }
}
