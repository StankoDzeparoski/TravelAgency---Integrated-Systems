using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TravelAgency.Domain.DomainModels;
using TravelAgencyIS.Service.Interface;

namespace TravelAgencyIS.Web.Controllers
{
    public class TravelAgencyController : Controller
    {
        private readonly ITravelPackageService _travelPackageService;
        private readonly IBookingService _bookingService;
        private readonly ICustomerService _customerService;

        public TravelAgencyController(ITravelPackageService travelPackageService, IBookingService bookingService, ICustomerService customerService)
        {
            _travelPackageService = travelPackageService;
            _bookingService = bookingService;
            _customerService = customerService;
        }

        // GET: TravelAgency
        public IActionResult Index()
        {
            // Get the current logged in user id
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            // Fetch all travel packages
            var packages = _travelPackageService.GetAll();
            return View(packages);
        }

        // GET: TravelAgency/MyBookings
        public IActionResult MyBookings()
        {
            // Get the current logged in user id
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }



            // Fetch the customer with their bookings
            var customer = _customerService.GetById(userId);

            if (customer == null)
            {
                return NotFound("Customer not found.");
            }

            var bookings = customer.bookings?.ToList() ?? new List<Booking>();

            return View(bookings);
        }

    }
}
