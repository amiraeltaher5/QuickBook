using Microsoft.AspNetCore.Mvc;
using QuickBookPro.Services.BusinessServices;

namespace QuickBookPro.Controllers
{
    public class BusinessController : Controller
    {
        private readonly IDynamicPricingService _dynamicPricingService;
        private readonly ICustomerLoyaltyService _customerLoyaltyService;
        private readonly ISmartRescheduleService _smartRescheduleService;
        private readonly IRevenueService _revenueService;

        public BusinessController(
            IDynamicPricingService dynamicPricingService,
            ICustomerLoyaltyService customerLoyaltyService,
            ISmartRescheduleService smartRescheduleService,
            IRevenueService revenueService)
        {
            _dynamicPricingService = dynamicPricingService;
            _customerLoyaltyService = customerLoyaltyService;
            _smartRescheduleService = smartRescheduleService;
            _revenueService = revenueService;
        }

        public IActionResult Loyalty()
        {
            var topCustomers = _customerLoyaltyService.GetTopCustomers();
            return View(topCustomers);
        }

        public IActionResult Revenue()
        {
            ViewBag.DailyRevenue = _revenueService.GetDailyRevenue(DateTime.Today);
            ViewBag.WeeklyRevenue = _revenueService.GetWeeklyRevenue(DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek));
            ViewBag.TopServices = _revenueService.GetTopEarningServices();
            return View();
        }

        public IActionResult Reschedule()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Reschedule(string serviceName, DateTime requestedDate)
        {
            var suggestions = _smartRescheduleService.SuggestAlternatives(serviceName, requestedDate);
            ViewBag.ServiceName = serviceName;
            ViewBag.RequestedDate = requestedDate;
            ViewBag.Suggestions = suggestions;
            return View();
        }
    }
}
