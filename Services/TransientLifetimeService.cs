namespace QuickBookPro.Services
{
    public class TransientLifetimeService
    {
        public string Id { get; } = Guid.NewGuid().ToString();
    }
}