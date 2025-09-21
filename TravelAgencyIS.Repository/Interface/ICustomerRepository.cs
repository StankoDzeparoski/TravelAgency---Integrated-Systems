using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Repository.Interface;

public interface ICustomerRepository
{
    public Customer? GetById(string id);
}