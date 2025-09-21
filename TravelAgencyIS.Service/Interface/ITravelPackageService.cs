using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Service.Interface;

public interface ITravelPackageService
{
    List<TravelPackage> GetAll();
    TravelPackage? GetById(Guid id);
    TravelPackage Insert(TravelPackage flight);
    ICollection<TravelPackage> InsertMany(ICollection<TravelPackage> flights);
    TravelPackage Update(TravelPackage flight);
    TravelPackage DeleteById(Guid id);
}