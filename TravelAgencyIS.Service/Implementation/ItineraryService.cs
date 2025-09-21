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
    public class ItineraryService : IItineraryService
    {

        private readonly IRepository<Itinerary> _repository;

        public ItineraryService(IRepository<Itinerary> repository)
        {
            _repository = repository;
        }

        public List<Itinerary> GetAll()
        {
            return _repository.GetAll(selector: x => x, include: x => x.Include(y => y.travelPackage)).ToList();
        }

        public Itinerary? GetById(Guid id)
        {
            return _repository.Get(selector: x => x, predicate: x => x.Id == id, include: x => x.Include(y => y.travelPackage));
        }

        public Itinerary Insert(Itinerary itinerary)
        {
            return _repository.Insert(itinerary);
        }

        public ICollection<Itinerary> InsertMany(ICollection<Itinerary> itineraries)
        {
            return _repository.InsertMany(itineraries);
        }

        public Itinerary Update(Itinerary itinerary)
        {
            return _repository.Update(itinerary);
        }

        public Itinerary DeleteById(Guid id)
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
