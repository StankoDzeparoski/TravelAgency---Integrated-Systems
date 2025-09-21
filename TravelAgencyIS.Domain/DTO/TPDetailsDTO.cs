using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgency.Domain.DomainModels;

namespace TravelAgencyIS.Domain.DTO
{
    public class TPDetailsDTO
    {
        public TravelPackage TravelPackage { get; set; } = null!;
        public List<WeatherDTO> WeatherForecast { get; set; }
    }

}
