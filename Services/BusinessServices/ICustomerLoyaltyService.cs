using QuickBookPro.Models;

namespace QuickBookPro.Services.BusinessServices
{
    /// <summary>
    /// Manages customer loyalty points and levels.
    /// Separated from controller to follow Single Responsibility Principle.
    /// Demonstrates Dependency Inversion — controller depends on abstraction not implementation.
    /// </summary>
    public interface ICustomerLoyaltyService
    {
        int GetPoints(string customerName);
        string GetLevel(string customerName);
        IEnumerable<(string CustomerName, int Points, string Level)> GetTopCustomers();
    }
}