using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Service.Interface;

public interface IBookingService
{
    List<Booking> GetAll();
    Booking? GetById(Guid id);
    Booking CreateBooking(string customerId, Guid travelPackageId, DateOnly bookingDate, int numberOfPeople);
    ICollection<Booking> InsertMany(ICollection<Booking> flights);
    Booking Update(Booking flight);
    Booking DeleteById(Guid id);
}