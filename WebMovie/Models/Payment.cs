using System.ComponentModel.DataAnnotations;

namespace WebMovie.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public int BookingId { get; set; }
        [StringLength(30)]
        public string Method { get; set; } = null!; // VNPay | MoMo | Cash | Stripe 
        public decimal Amount { get; set; }
        public DateTime? PaidAt { get; set; }
        [StringLength(100)]
        public string? TransactionId { get; set; }
        public string? GatewayResponse { get; set; } // Log JSON 
        [StringLength(20)]
        public string Status { get; set; } = null!; // Pending | Success | Failed | Refunded 

        // Navigation Properties 
        public virtual Booking Booking { get; set; } = null!; 
    }
}
