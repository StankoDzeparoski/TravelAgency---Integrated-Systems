using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace TravelAgency.Domain.DomainModels
{
    public class Customer : IdentityUser
    {
        public string? firstName { get; set; }
        public string? lastName { get; set; }
        public string? phone { get; set; }
        public virtual ICollection<Booking>? bookings { get; set; }
    }
}
