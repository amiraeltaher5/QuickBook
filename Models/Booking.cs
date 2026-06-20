using System.ComponentModel.DataAnnotations;

namespace QuickBookPro.Models
{
    public class Booking : BaseEntity
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string CustomerName { get; set; } = null!;

        [Required]
        [StringLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string ServiceName { get; set; } = null!;

        [Required]
        public DateTime AppointmentDate { get; set; }

        [Required]
        [Range(1, 10000)]
        public decimal Price { get; set; }
    }
}