using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Repository
{
    public class ApplicationDbContext : IdentityDbContext<Customer>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<TravelPackage> TravelPackage { get; set; } = default!;
        public DbSet<Itinerary> Itinerary { get; set; } = default!;
        public DbSet<Booking> Booking { get; set; } = default!;
        public DbSet<Customer> Customers { get; set; }
    }
}
