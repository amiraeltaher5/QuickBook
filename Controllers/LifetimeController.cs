using Microsoft.AspNetCore.Mvc;
using QuickBookPro.Services;

namespace QuickBookPro.Controllers
{
    public class LifetimeController : Controller
    {
        private readonly TransientLifetimeService _transient1;
        private readonly TransientLifetimeService _transient2;
        private readonly ScopedLifetimeService _scoped1;
        private readonly ScopedLifetimeService _scoped2;
        private readonly SingletonLifetimeService _singleton1;
        private readonly SingletonLifetimeService _singleton2;

        public LifetimeController(
            TransientLifetimeService transient1,
            TransientLifetimeService transient2,
            ScopedLifetimeService scoped1,
            ScopedLifetimeService scoped2,
            SingletonLifetimeService singleton1,
            SingletonLifetimeService singleton2)
        {
            _transient1 = transient1;
            _transient2 = transient2;
            _scoped1 = scoped1;
            _scoped2 = scoped2;
            _singleton1 = singleton1;
            _singleton2 = singleton2;
        }

        public IActionResult Index()
        {
            ViewBag.Transient1 = _transient1.Id;
            ViewBag.Transient2 = _transient2.Id;
            ViewBag.Scoped1 = _scoped1.Id;
            ViewBag.Scoped2 = _scoped2.Id;
            ViewBag.Singleton1 = _singleton1.Id;
            ViewBag.Singleton2 = _singleton2.Id;
            return View();
        }
    }
}
