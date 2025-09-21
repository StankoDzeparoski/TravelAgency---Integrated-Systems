using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DomainModels
{
    public class Itinerary : BaseEntity
    {
        public string? dayPlan { get; set; }
        public DateOnly date { get; set; }

        public Guid travelPackageId { get; set; }
        public TravelPackage? travelPackage { get; set; }
    }
}
