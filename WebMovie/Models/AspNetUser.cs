using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMovie.Models
{
    public class AspNetUser : IdentityUser<int>
    {
        public string? FullName { get; set; }
        public string? ResetOtpCode { get; set; }
        public DateTime? OtpExpiry { get; set; }

        [InverseProperty(nameof(Booking.Customer))]
        public virtual ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();

        [InverseProperty(nameof(Booking.Staff))]
        public virtual ICollection<Booking> StaffBookings { get; set; }
            = new List<Booking>();

        public virtual ICollection<Review> Reviews { get; set; }
            = new List<Review>();

        public virtual ICollection<ShowtimeSeat> HeldSeats { get; set; }
            = new List<ShowtimeSeat>();
    }
}
