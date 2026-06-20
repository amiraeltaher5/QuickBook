using QuickBookPro.Context;
using QuickBookPro.Models;

namespace QuickBookPro.Services.BusinessServices
{
    public class DynamicPricingService : IDynamicPricingService
    {
        private readonly QuickBookDbContext _context;

        public DynamicPricingService(QuickBookDbContext context)
        {
            _context = context;
        }

        public decimal CalculatePrice(Booking booking)
        {
            decimal basePrice = booking.Price;

            // Peak hours rule — weekends cost more
            if (booking.AppointmentDate.DayOfWeek == DayOfWeek.Friday ||
                booking.AppointmentDate.DayOfWeek == DayOfWeek.Saturday)
            {
                basePrice *= 1.25m; // 25% increase on weekends
            }

            // High demand rule — if more than 3 bookings on same day
            int bookingsOnSameDay = _context.Bookings
                .Count(b => b.AppointmentDate.Date == booking.AppointmentDate.Date);

            if (bookingsOnSameDay > 3)
            {
                basePrice *= 1.15m; // 15% increase on busy days
            }

            // VIP discount — if customer has more than 5 bookings
            int customerBookings = _context.Bookings
                .Count(b => b.CustomerName == booking.CustomerName);

            if (customerBookings > 5)
            {
                basePrice *= 0.85m; // 15% discount for VIP customers
            }

            return Math.Round(basePrice, 2);
        }
    }
}