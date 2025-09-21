using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TravelAgency.Domain.DomainModels
{
    public class TravelPackage : BaseEntity
    {
        public string? name { get; set; }
        public string? destination { get; set; }
        public decimal price { get; set; }
        public string? imgHref { get; set; }
        public int durationDays { get; set; }
        public DateOnly startDate { get; set; }
        public DateOnly endDate => startDate.AddDays(durationDays - 1);
        public int numberOfPeople { get; set; }
        public string? description { get; set; }
        public string? perks { get; set; }

        public virtual ICollection<Itinerary>? itineraries { get; set; }
        public virtual ICollection<Booking>? bookings { get; set; }
    }
}
