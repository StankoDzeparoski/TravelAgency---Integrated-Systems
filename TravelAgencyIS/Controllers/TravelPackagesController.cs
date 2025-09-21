using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgency.Domain;
using TravelAgencyIS.Repository;
using TravelAgencyIS.Service.Interface;
using TravelAgencyIS.Domain.DTO;

namespace TravelAgencyIS.Web.Controllers
{
    public class TravelPackagesController : Controller
    {
        private readonly ITravelPackageService _travelPackageService;
        private readonly IDataFetchService _dataFetchService;

        public TravelPackagesController(ITravelPackageService travelPackageService, IDataFetchService dataFetchService)
        {
            _travelPackageService = travelPackageService;
            _dataFetchService = dataFetchService;
        }

        // GET: TravelPackages
        public IActionResult Index()
        {
            return View(_travelPackageService.GetAll());
        }

        // GET: TravelPackages/Details/5
        public async Task<IActionResult> Details(Guid id)
        {
            var package = _travelPackageService.GetById(id);
            if (package == null) return NotFound();

            var weatherForecast = await _dataFetchService.GetWeatherAsync(package.destination, package.startDate, package.durationDays);

            var vm = new TPDetailsDTO
            {
                TravelPackage = package,
                WeatherForecast = weatherForecast
            };

            return View(vm);
        }



        // GET: TravelPackages/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TravelPackages/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("name,destination,price,imgHref,durationDays,startDate,numberOfPeople,description,perks,Id")] TravelPackage travelPackage)
        {
            if (ModelState.IsValid)
            {
                travelPackage.Id = Guid.NewGuid();
                _travelPackageService.Insert(travelPackage);
                return RedirectToAction(nameof(Index));
            }
            return View(travelPackage);
        }

        // GET: TravelPackages/Edit/5
        public IActionResult Edit(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPackage = _travelPackageService.GetById(id.Value);
            if (travelPackage == null)
            {
                return NotFound();
            }
            return View(travelPackage);
        }

        // POST: TravelPackages/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, [Bind("name,destination,price,imgHref,durationDays,startDate,numberOfPeople,description,perks,Id")] TravelPackage travelPackage)
        {
            if (id != travelPackage.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _travelPackageService.Update(travelPackage);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TravelPackageExists(travelPackage.Id))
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
            return View(travelPackage);
        }

        // GET: TravelPackages/Delete/5
        public IActionResult Delete(Guid? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var travelPackage = _travelPackageService.GetById(id.Value);
            if (travelPackage == null)
            {
                return NotFound();
            }

            return View(travelPackage);
        }

        // POST: TravelPackages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var travelPackage = _travelPackageService.GetById(id);
            if (travelPackage != null)
            {
                _travelPackageService.DeleteById(id);
            }

            return RedirectToAction(nameof(Index));
        }

        private bool TravelPackageExists(Guid id)
        {
            return _travelPackageService.GetById(id) !=null;
        }
    }
}
