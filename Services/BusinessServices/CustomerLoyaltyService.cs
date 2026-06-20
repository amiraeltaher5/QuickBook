using QuickBookPro.Context;

namespace QuickBookPro.Services.BusinessServices
{
    public class CustomerLoyaltyService : ICustomerLoyaltyService
    {
        private readonly QuickBookDbContext _context;

        public CustomerLoyaltyService(QuickBookDbContext context)
        {
            _context = context;
        }

        public int GetPoints(string customerName)
        {
            int bookingCount = _context.Bookings
                .Count(b => b.CustomerName == customerName);

            return bookingCount * 10; // 10 points per booking
        }

        public string GetLevel(string customerName)
        {
            int points = GetPoints(customerName);

            if (points >= 100) return "👑 VIP";
            if (points >= 50) return "🥇 Gold";
            if (points >= 20) return "🥈 Silver";
            return "🥉 Bronze";
        }

        public IEnumerable<(string CustomerName, int Points, string Level)> GetTopCustomers()
        {
            return _context.Bookings
                .GroupBy(b => b.CustomerName)
                .Select(g => new
                {
                    CustomerName = g.Key,
                    Points = g.Count() * 10
                })
                .OrderByDescending(x => x.Points)
                .Take(5)
                .AsEnumerable()
                .Select(x => (x.CustomerName, x.Points, GetLevel(x.CustomerName)));
        }
    }
}