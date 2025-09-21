using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TravelAgencyIS.Domain.DTO;

namespace TravelAgencyIS.Service.Interface
{
    public interface IDataFetchService
    {
        Task<List<WeatherDTO>> GetWeatherAsync(string city, DateOnly startDate, int durationDays);
    }
}
