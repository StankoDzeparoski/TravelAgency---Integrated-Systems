using CoursesApplication.Repository.Implementation;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;
using TravelAgencyIS.Repository;
using TravelAgencyIS.Repository.Interface;
using TravelAgencyIS.Service.Interface;

namespace TravelAgencyIS.Service.Implementation
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }

        public Customer? GetById(string id)
        {
            return _customerRepository.GetById(id);
        }
    }
}
