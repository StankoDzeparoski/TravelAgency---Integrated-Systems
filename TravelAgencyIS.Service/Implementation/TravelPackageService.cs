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
    public class TravelPackageService : ITravelPackageService
    {

        private readonly IRepository<TravelPackage> _repository;

        public TravelPackageService(IRepository<TravelPackage> repository)
        {
            _repository = repository;
        }

        public List<TravelPackage> GetAll()
        {
            return _repository.GetAll(selector: x => x, include: x => x.Include(y => y.itineraries).Include(y => y.bookings).ThenInclude(k => k.customer)).ToList();
        }

        public TravelPackage? GetById(Guid id)
        {
            return _repository.Get(selector: x => x, predicate: x => x.Id == id, include: x => x.Include(y => y.itineraries).Include(y => y.bookings).ThenInclude(k => k.customer));
        }

        public TravelPackage Insert(TravelPackage travelPackage)
        {
            return _repository.Insert(travelPackage);
        }

        public ICollection<TravelPackage> InsertMany(ICollection<TravelPackage> travelPackages)
        {
            return _repository.InsertMany(travelPackages);
        }

        public TravelPackage Update(TravelPackage travelPackage)
        {
            return _repository.Update(travelPackage);
        }

        public TravelPackage DeleteById(Guid id)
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
