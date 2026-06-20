using QuickBookPro.Context;
using QuickBookPro.Models;

namespace QuickBookPro.Services
{
    public class BookingHistoryService : IBookingHistoryService
    {
        private readonly QuickBookDbContext _context;

        public BookingHistoryService(QuickBookDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Booking> GetPastBookings()
        {
            return _context.Bookings
                .Where(b => b.AppointmentDate.Date < DateTime.Today)
                .OrderByDescending(b => b.AppointmentDate)
                .ToList();
        }
    }
}