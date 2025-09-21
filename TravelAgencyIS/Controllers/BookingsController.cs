using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgencyIS.Domain.DTO;
using TravelAgencyIS.Repository;
using TravelAgencyIS.Service.Implementation;
using TravelAgencyIS.Service.Interface;

namespace TravelAgencyIS.Web.Controllers
{
    public class BookingsController : Controller
    {
        private readonly IBookingService _bookingService;
        private readonly ITravelPackageService _travelPackageService;
        private readonly IDataFetchService _dataFetchService;

        public BookingsController(IBookingService bookingService, ITravelPackageService travelPackageService, IDataFetchService dataFetchService)
        {
            _bookingService = bookingService;
            _travelPackageService = travelPackageService;
            _dataFetchService = dataFetchService;
        }


        // GET: Bookings
        public IActionResult Index()
        {
            return View(_bookingService.GetAll());
        }

        // GET: Bookings/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = _bookingService.GetById(id.Value);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create(Guid? travelPackageId = null)
        {

            // Get the current logged in user id
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToPage("/Account/Login", new { area = "Identity" });
            }

            // Fetch all packages for dropdown
            var packages = _travelPackageService.GetAll()
                .Select(p => new
                {
                    p.Id,
                    Display = $"{p.name} - {p.price:C}",
                    MaxNumberOfPeople = p.numberOfPeople,
                    StartDate = p.startDate
                }).ToList();

            ViewData["TravelPackageId"] = new SelectList(packages, "Id", "Display", travelPackageId);

            var dto = new CreateBookingDto();

            if (travelPackageId.HasValue)
            {
                var package = packages.FirstOrDefault(p => p.Id == travelPackageId.Value);
                if (package != null)
                {
                    dto.MaxNumberOfPeople = package.MaxNumberOfPeople;
                    dto.MaxBookingDate = package.StartDate.AddDays(-1);
                    dto.TravelPackageId = travelPackageId.Value;
                }
            }
            else if (packages.Any())
            {
                // Pick the first package as default
                var package = packages.First();
                dto.MaxNumberOfPeople = package.MaxNumberOfPeople;
                dto.MaxBookingDate = package.StartDate.AddDays(-1);
                dto.TravelPackageId = package.Id;
            }

            // Pass the package data to JS for dynamic updates
            ViewBag.PackageData = packages;

            return View(dto);
        }



        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateBookingDto dto)
        {
            var package = _travelPackageService.GetById(dto.TravelPackageId);

            // Server-side validation
            if (dto.NumberOfPeople <= 0 || (package != null && dto.NumberOfPeople > package.numberOfPeople))
            {
                ModelState.AddModelError("NumberOfPeople", $"Number of people must be between 1 and {package?.numberOfPeople ?? 1}");
            }

            if (package != null && dto.BookingDate >= package.startDate)
            {
                ModelState.AddModelError("BookingDate", $"Booking date must be before the package start date ({package.startDate:yyyy-MM-dd})");
            }

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                try
                {
                    _bookingService.CreateBooking(userId, dto.TravelPackageId, dto.BookingDate, dto.NumberOfPeople);
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }

            // Re-populate the dropdown if model state is invalid
            var packages = _travelPackageService.GetAll()
                .Select(p => new { p.Id, Display = $"{p.name} - {p.price:C}" });
            ViewData["TravelPackageId"] = new SelectList(packages, "Id", "Display", dto.TravelPackageId);

            // Pass max values for validation
            dto.MaxNumberOfPeople = package?.numberOfPeople ?? 1;
            dto.MaxBookingDate = package?.startDate.AddDays(-1);

            return View(dto);
        }


        // GET: Bookings/CreateBookingTravelAgency/{travelPackageId}
        public async Task<IActionResult> CreateBookingTravelAgency(Guid travelPackageId)
        {
            var package = _travelPackageService.GetById(travelPackageId);
            if (package == null) return NotFound();

            // await the async call and store the List<WeatherDTO>
            var weatherForecast = await _dataFetchService.GetWeatherAsync(package.destination, package.startDate, package.durationDays);

            var dto = new CreateBookingDto
            {
                TravelPackageId = package.Id,
                TravelPackage = package,
                MaxNumberOfPeople = package.numberOfPeople,
                MaxBookingDate = package.startDate.AddDays(-1),
                WeatherForecast = weatherForecast
            };

            return View(dto);
        }

        // POST: Bookings/CreateBookingTravelAgency
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateBookingTravelAgency(CreateBookingDto dto)
        {
            var package = _travelPackageService.GetById(dto.TravelPackageId);
            if (package == null) return NotFound();

            // Server-side validation
            if (dto.NumberOfPeople <= 0 || dto.NumberOfPeople > package.numberOfPeople)
                ModelState.AddModelError("NumberOfPeople", $"Number of people must be between 1 and {package.numberOfPeople}");

            if (dto.BookingDate >= package.startDate)
                ModelState.AddModelError("BookingDate", $"Booking date must be before the package start date ({package.startDate:yyyy-MM-dd})");

            if (ModelState.IsValid)
            {
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

                try
                {
                    _bookingService.CreateBooking(userId, dto.TravelPackageId, dto.BookingDate, dto.NumberOfPeople);
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError(string.Empty, ex.Message);
                }
            }


            // validation failed -> re-populate info and re-fetch the list
            dto.TravelPackage = package;
            dto.MaxNumberOfPeople = package.numberOfPeople;
            dto.MaxBookingDate = package.startDate.AddDays(-1);
            dto.WeatherForecast = await _dataFetchService.GetWeatherAsync(package.destination, package.startDate, package.durationDays);

            return View(dto);
        }




        // GET: Bookings/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = _bookingService.GetById(id.Value);
            if (booking == null)
            {
                return NotFound();
            }
            ViewData["travelPackageId"] = new SelectList(_travelPackageService.GetAll(), "Id", "name", booking.travelPackageId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("bookingDate,numberOfPeople,customerId,travelPackageId,Id")] Booking booking)
        {
            if (id != booking.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _bookingService.Update(booking);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["travelPackageId"] = new SelectList(_travelPackageService.GetAll(), "Id", "Id", booking.travelPackageId);
            return View(booking);
        }


        // GET: Bookings/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var booking = _bookingService.GetById(id.Value);
            if (booking == null)
            {
                return NotFound();
            }

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var booking = _bookingService.GetById(id);
            if (booking != null)
            {
                _bookingService.DeleteById(booking.Id);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(Guid id)
        {
            return _bookingService.GetById(id) != null;
        }
    }
}
