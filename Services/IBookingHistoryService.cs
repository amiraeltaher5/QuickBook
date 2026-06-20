using QuickBookPro.Models;

namespace QuickBookPro.Services
{
    public interface IBookingHistoryService
    {
        IEnumerable<Booking> GetPastBookings();
    }
}