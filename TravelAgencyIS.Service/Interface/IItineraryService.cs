using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Service.Interface;

public interface IItineraryService
{
    List<Itinerary> GetAll();
    Itinerary? GetById(Guid id);
    Itinerary Insert(Itinerary flight);
    ICollection<Itinerary> InsertMany(ICollection<Itinerary> flights);
    Itinerary Update(Itinerary flight);
    Itinerary DeleteById(Guid id);
}