using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Domain.DTO
{
    public class CreateBookingDto
    {
        public DateOnly BookingDate { get; set; }
        public int NumberOfPeople { get; set; }
        public Guid TravelPackageId { get; set; }
        public TravelPackage? TravelPackage { get; set; }
        public int MaxNumberOfPeople { get; set; }
        public DateOnly? MaxBookingDate { get; set; }
        public List<WeatherDTO> WeatherForecast { get; set; } = new();
    }

}
