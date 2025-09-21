using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using TravelAgencyIS.Domain.DTO;
using TravelAgencyIS.Service.Interface;

namespace TravelAgencyIS.Service.Implementation
{
    public class DataFetchService : IDataFetchService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "HHFFWSNMBAE94R7UAX3YYHDAE"; // replace with your actual key

        public DataFetchService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Now works with Visual Crossing, aligned to travel package startDate
        public async Task<List<WeatherDTO>> GetWeatherAsync(string city, DateOnly startDate, int durationDays)
        {
            var endDate = startDate.AddDays(durationDays-1); 
            var url =
                $"https://weather.visualcrossing.com/VisualCrossingWebServices/rest/services/timeline/{city}/{startDate:yyyy-MM-dd}/{endDate:yyyy-MM-dd}?unitGroup=metric&key={_apiKey}&include=days";

            var response = await _httpClient.GetFromJsonAsync<VisualCrossingResponse>(url);

            if (response == null || response.Days == null)
                return new List<WeatherDTO>();

            var result = new List<WeatherDTO>();
            foreach (var d in response.Days)
            {
                if (!DateOnly.TryParse(d.Datetime, out var date))
                    continue;

                result.Add(new WeatherDTO
                {
                    Date = date,
                    MinTemp = d.TempMin,
                    MaxTemp = d.TempMax,
                    Description = d.Conditions ?? "Forecast"
                });
            }

            return result;
        }
    }

    // Response models for Visual Crossing
    public class VisualCrossingResponse
    {
        public List<VisualCrossingDay> Days { get; set; }
    }

    public class VisualCrossingDay
    {
        public string Datetime { get; set; } // e.g. "2025-09-20"
        public double TempMin { get; set; }
        public double TempMax { get; set; }
        public string Conditions { get; set; } // e.g. "Partially cloudy"
    }
}
