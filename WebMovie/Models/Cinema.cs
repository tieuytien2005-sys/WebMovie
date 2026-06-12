using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebMovie.Models
{
    [Table("Cinema")]
    public class Cinema
    {
        public int Id { get; set; }
        [StringLength(150)]
        public string Name { get; set; } = null!; 
        [StringLength(300)]
        public string Address { get; set; } = null!; 
        [StringLength(100)]
        public string City { get; set; } = null!; 
        [StringLength(20)]
        public string? Phone { get; set; }
        public virtual ICollection<Hall> Halls { get; set; } = new List<Hall>();
    }
}
