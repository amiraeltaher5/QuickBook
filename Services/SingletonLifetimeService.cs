namespace QuickBookPro.Services
{
    public class SingletonLifetimeService
    {
        public string Id { get; } = Guid.NewGuid().ToString();
    }
}