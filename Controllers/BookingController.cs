using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuickBookPro.Filters;
using QuickBookPro.Models;
using QuickBookPro.Services;
using QuickBookPro.ViewModels;

namespace QuickBookPro.Controllers
{
    // [Authorize] 
    [LogActionFilter]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly IBookingHistoryService _bookingHistoryService;

        public BookingController(IBookingService bookingService, IBookingHistoryService bookingHistoryService)
        {
            _bookingService = bookingService;
            _bookingHistoryService = bookingHistoryService;
        }

        public IActionResult Index()
        {
            int visitCount = HttpContext.Session.GetInt32("VisitCount") ?? 0;
            visitCount++;
            HttpContext.Session.SetInt32("VisitCount", visitCount);
            ViewBag.VisitCount = visitCount;

            var bookings = _bookingService.GetAll();
            return View(bookings);
        }

        public IActionResult New()
        {
            var staffName = Request.Cookies["StaffName"];
            var vm = new BookingVM();
            if (staffName != null)
                vm.CustomerName = staffName;
            return View(vm);
        }

        [HttpPost]
        public IActionResult New(BookingVM vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            Booking booking = new()
            {
                CustomerName = vm.CustomerName,
                Phone = vm.Phone,
                ServiceName = vm.ServiceName,
                AppointmentDate = vm.AppointmentDate,
                Price = vm.Price
            };

            _bookingService.Add(booking);

            Response.Cookies.Append("StaffName", vm.CustomerName);
            TempData["SuccessMessage"] = "Booking saved successfully!";

            return RedirectToAction("Index");
        }

        [AcceptVerbs("GET", "POST")]
        public IActionResult CheckServiceName(string serviceName, DateTime appointmentDate)
        {
            var exists = _bookingService.GetAll()
                .Any(b => b.ServiceName == serviceName && b.AppointmentDate.Date == appointmentDate.Date);

            if (exists)
                return Json("That service is already booked for this date.");

            return Json(true);
        }

        public IActionResult History()
        {
            var pastBookings = _bookingHistoryService.GetPastBookings();
            return View(pastBookings);
        }

        // تبع الفيلتر
        public IActionResult Logs()
        {
            var logs = HttpContext.Session.GetString("Logs") ?? "No logs yet.";
            ViewBag.Logs = logs;
            return View();
        }

        // الحذف
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            _bookingService.Delete(id);
            TempData["SuccessMessage"] = "Booking deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}