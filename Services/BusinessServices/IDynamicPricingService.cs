using QuickBookPro.Models;

namespace QuickBookPro.Services.BusinessServices
{
    /// <summary>
    /// Handles dynamic pricing logic for bookings.
    /// Separated from controller to follow Single Responsibility Principle.
    /// Demonstrates Open/Closed Principle — new pricing rules can be added without modifying existing code.
    /// </summary>
    public interface IDynamicPricingService
    {
        decimal CalculatePrice(Booking booking);
    }
}