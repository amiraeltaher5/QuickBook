using QuickBookPro.Models;

namespace QuickBookPro.Services.BusinessServices
{
    /// <summary>
    /// Suggests alternative appointment slots when a time conflict occurs.
    /// Separated from controller to follow Single Responsibility Principle.
    /// Demonstrates Open/Closed Principle — new suggestion strategies can be added without modifying existing code.
    /// </summary>
    public interface ISmartRescheduleService
    {
        IEnumerable<DateTime> SuggestAlternatives(string serviceName, DateTime requestedDate);
    }
}