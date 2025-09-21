using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgencyIS.Repository;
using TravelAgencyIS.Service.Interface;

namespace TravelAgencyIS.Web.Controllers
{
    public class ItinerariesController : Controller
    {
        private readonly IItineraryService _itineraryService;
        private readonly ITravelPackageService _travelPackageService;

        public ItinerariesController(IItineraryService itineraryService, ITravelPackageService travelPackageService)
        {
            _itineraryService = itineraryService;
            _travelPackageService = travelPackageService;
        }

        // GET: Itineraries
        public IActionResult Index()
        {
            return View(_itineraryService.GetAll());
        }

        // GET: Itineraries/Details/5
        public IActionResult Details(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itinerary = _itineraryService.GetById(id.Value);
            if (itinerary == null)
            {
                return NotFound();
            }

            return View(itinerary);
        }

        // GET: Itineraries/Create
        public IActionResult Create()
        {
            // Prepare lightweight TravelPackage objects for JS
            var packages = _travelPackageService.GetAll()
                .Select(p => new
                {
                    p.Id,
                    Name = p.name,
                    StartDate = p.startDate.ToString("yyyy-MM-dd"),
                    EndDate = p.endDate.ToString("yyyy-MM-dd")
                }).ToList();

            // Pass JSON to View
            ViewBag.PackagesJson = System.Text.Json.JsonSerializer.Serialize(packages);

            ViewData["travelPackageId"] = new SelectList(_travelPackageService.GetAll(), "Id", "name");
            return View();
        }

        // POST: Itineraries/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("dayPlan,date,travelPackageId,Id")] Itinerary itinerary)
        {
            var package = _travelPackageService.GetById(itinerary.travelPackageId);

            // Validate date is within package
            if (package != null && (itinerary.date < package.startDate || itinerary.date > package.endDate))
            {
                ModelState.AddModelError("date", $"Date must be between {package.startDate:yyyy-MM-dd} and {package.endDate:yyyy-MM-dd}");
            }

            if (ModelState.IsValid)
            {
                itinerary.Id = Guid.NewGuid();
                _itineraryService.Insert(itinerary);
                return RedirectToAction(nameof(Index));
            }

            ViewData["travelPackageId"] = new SelectList(_travelPackageService.GetAll(), "Id", "name", itinerary.travelPackageId);
            return View(itinerary);
        }



        // GET: Itineraries/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itinerary = _itineraryService.GetById(id.Value);
            if (itinerary == null)
            {
                return NotFound();
            }
            ViewData["travelPackageId"] = new SelectList(_travelPackageService.GetAll(), "Id", "Id", itinerary.travelPackageId);
            return View(itinerary);
        }

        // POST: Itineraries/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("dayPlan,date,travelPackageId,Id")] Itinerary itinerary)
        {
            if (id != itinerary.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _itineraryService.Update(itinerary);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ItineraryExists(itinerary.Id))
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
            ViewData["travelPackageId"] = new SelectList(_travelPackageService.GetAll(), "Id", "Id", itinerary.travelPackageId);
            return View(itinerary);
        }

        // GET: Itineraries/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var itinerary = _itineraryService.GetById(id.Value);
            if (itinerary == null)
            {
                return NotFound();
            }

            return View(itinerary);
        }

        // POST: Itineraries/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var itinerary = _itineraryService.GetById(id);
            if (itinerary != null)
            {
                _itineraryService.DeleteById(id);
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ItineraryExists(Guid id)
        {
            return _itineraryService.GetById(id) != null;
        }
    }
}
