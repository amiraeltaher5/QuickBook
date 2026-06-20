using QuickBookPro.Context;

namespace QuickBookPro.Services.BusinessServices
{
    public class SmartRescheduleService : ISmartRescheduleService
    {
        private readonly QuickBookDbContext _context;

        public SmartRescheduleService(QuickBookDbContext context)
        {
            _context = context;
        }

        public IEnumerable<DateTime> SuggestAlternatives(string serviceName, DateTime requestedDate)
        {
            var suggestions = new List<DateTime>();

            // Check next 7 days for available slots
            for (int i = 1; i <= 7; i++)
            {
                DateTime candidate = requestedDate.AddDays(i);

                bool isBooked = _context.Bookings.Any(b =>
                    b.ServiceName == serviceName &&
                    b.AppointmentDate.Date == candidate.Date);

                if (!isBooked)
                {
                    suggestions.Add(candidate);
                }

                if (suggestions.Count == 3)
                    break;
            }

            return suggestions;
        }
    }
}