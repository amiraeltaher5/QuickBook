namespace QuickBookPro.Services.BusinessServices
{
    /// <summary>
    /// Handles revenue calculations and reporting for the business.
    /// Separated from controller to follow Single Responsibility Principle.
    /// Demonstrates Dependency Inversion — high-level modules depend on abstractions.
    /// </summary>
    public interface IRevenueService
    {
        decimal GetDailyRevenue(DateTime date);
        decimal GetWeeklyRevenue(DateTime startOfWeek);
        IEnumerable<(string ServiceName, decimal TotalRevenue)> GetTopEarningServices();
    }
}