using Microsoft.EntityFrameworkCore;
using QuickBookPro.Context;
using QuickBookPro.Models;

namespace QuickBookPro.Services
{
    public class BookingService : IBookingService
    {
        private readonly QuickBookDbContext _context;

        public BookingService(QuickBookDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Booking> GetAll()
        {
            return _context.Bookings.ToList();
        }

        public Booking GetById(int id)
        {
            return _context.Bookings.Find(id);
        }

        public void Add(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public void Update(Booking booking)
        {
            _context.Bookings.Update(booking);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = GetById(id);
            if (booking != null)
            {
                booking.IsDeleted = true;
                _context.SaveChanges();
            }
        }
    }
}