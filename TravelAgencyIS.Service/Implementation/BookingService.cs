using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgencyIS.Repository.Interface;
using TravelAgencyIS.Service.Interface;

namespace TravelAgencyIS.Service.Implementation
{
    public class BookingService : IBookingService
    {
        private readonly IRepository<Booking> _repository;
        private readonly ITravelPackageService _travelPackageService;
        private readonly ICustomerService _customerService;

        public BookingService(IRepository<Booking> repository, ITravelPackageService travelPackageService, ICustomerService customerService)
        {
            _repository = repository;
            _travelPackageService = travelPackageService;
            _customerService = customerService;
        }

        public List<Booking> GetAll()
        {
            return _repository.GetAll(selector: x => x, include: x => x.Include(y => y.travelPackage).Include(y => y.customer)).ToList();
        }

        public Booking? GetById(Guid id)
        {
            return _repository.Get(selector: x => x, predicate: x => x.Id == id, include: x => x.Include(y => y.travelPackage).Include(y => y.customer));
        }

        public Booking CreateBooking(string customerId, Guid travelPackageId, DateOnly bookingDate, int numberOfPeople)
        {
            var customer = _customerService.GetById(customerId);
            var travelPackage = _travelPackageService.GetById(travelPackageId);

            if (customer?.bookings != null &&
                customer.bookings.Any(b => b.travelPackageId == travelPackageId))
            {
                throw new InvalidOperationException("You have already booked this travel package.");
            }

            var booking = new Booking
            {
                Id = Guid.NewGuid(),
                bookingDate = bookingDate,
                numberOfPeople = numberOfPeople,
                customerId = customerId,
                customer = customer,
                travelPackageId = travelPackageId,
                travelPackage = travelPackage
            };

            return _repository.Insert(booking);
        }


        public ICollection<Booking> InsertMany(ICollection<Booking> bookings)
        {
            return _repository.InsertMany(bookings);
        }

        public Booking Update(Booking booking)
        {
            return _repository.Update(booking);
        }

        public Booking DeleteById(Guid id)
        {
            var entity = GetById(id);

            if (entity == null)
            {
                throw new ArgumentNullException("");
            }

            return _repository.Delete(entity);
        }
    }
}
