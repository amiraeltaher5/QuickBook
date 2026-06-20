using Microsoft.AspNetCore.Mvc;
using QuickBookPro.Validations;
using System.ComponentModel.DataAnnotations;

namespace QuickBookPro.ViewModels
{
    public class BookingVM
    {
        [Required(ErrorMessage = "Customer Name is required")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 characters")]
        public string CustomerName { get; set; } = null!;

        [Required(ErrorMessage = "Phone is required")]
        [StringLength(20, ErrorMessage = "Phone must not exceed 20 characters")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage = "Service Name is required")]
        [Remote(action: "CheckServiceName", controller: "Booking", AdditionalFields = "AppointmentDate")]
        public string ServiceName { get; set; } = null!;

        [Required(ErrorMessage = "Appointment Date is required")]
        [FutureDate(ErrorMessage = "Appointment date must be today or in the future.")]
        public DateTime AppointmentDate { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Range(1, 10000, ErrorMessage = "Price must be between 1 and 10000")]
        public decimal Price { get; set; }
    }
}