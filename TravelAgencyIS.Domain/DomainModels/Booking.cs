using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DomainModels
{
    public class Booking : BaseEntity
    {
        public DateOnly bookingDate { get; set; }
        public int numberOfPeople { get; set; }

        public string customerId { get; set; }
        public Customer? customer { get; set; }

        public Guid travelPackageId { get; set; }
        public TravelPackage? travelPackage { get; set; }
    }
}
