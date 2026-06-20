namespace QuickBookPro.Services
{
    public class ScopedLifetimeService
    {
        public string Id { get; } = Guid.NewGuid().ToString();
    }
}