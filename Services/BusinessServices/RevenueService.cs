using QuickBookPro.Context;

namespace QuickBookPro.Services.BusinessServices
{
    public class RevenueService : IRevenueService
    {
        private readonly QuickBookDbContext _context;

        public RevenueService(QuickBookDbContext context)
        {
            _context = context;
        }

        public decimal GetDailyRevenue(DateTime date)
        {
            return _context.Bookings
                .Where(b => b.AppointmentDate.Date == date.Date)
                .Sum(b => b.Price);
        }

        public decimal GetWeeklyRevenue(DateTime startOfWeek)
        {
            DateTime endOfWeek = startOfWeek.AddDays(7);
            return _context.Bookings
                .Where(b => b.AppointmentDate.Date >= startOfWeek.Date &&
                            b.AppointmentDate.Date < endOfWeek.Date)
                .Sum(b => b.Price);
        }

        public IEnumerable<(string ServiceName, decimal TotalRevenue)> GetTopEarningServices()
        {
            return _context.Bookings
                .GroupBy(b => b.ServiceName)
                .Select(g => new
                {
                    ServiceName = g.Key,
                    TotalRevenue = g.Sum(b => b.Price)
                })
                .OrderByDescending(x => x.TotalRevenue)
                .Take(5)
                .AsEnumerable()
                .Select(x => (x.ServiceName, x.TotalRevenue));
        }
    }
}