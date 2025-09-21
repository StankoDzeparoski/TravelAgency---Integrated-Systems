using TravelAgency.Domain.DomainModels;
using Microsoft.EntityFrameworkCore;
using TravelAgencyIS.Repository;
using TravelAgencyIS.Repository.Interface;

namespace CoursesApplication.Repository.Implementation;

public class CustomerRepository : ICustomerRepository
{
    private readonly ApplicationDbContext _context;
    private readonly DbSet<Customer> _entities;

    public CustomerRepository(ApplicationDbContext context)
    {
        _context = context;
        _entities = context.Set<Customer>();
    }

    public Customer? GetById(string id)
    {
        return _context.Customers
                .Include(c => c.bookings)
                    .ThenInclude(b => b.travelPackage)
                .FirstOrDefault(c => c.Id == id);
        //return _entities.FirstOrDefault(x => x.Id == id);
    }

}
