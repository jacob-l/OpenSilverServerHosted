using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using OpenSilverServerHosted.Shared;

namespace OpenSilverApp.Services
{
    public class WeatherService
    {
        private readonly HttpClient _httpClient;

        public WeatherService()
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(GetBaseAddress())
            };
        }

        private static string GetBaseAddress()
        {
            // Get the base address from the current browser URL
            var uri = new Uri(System.Windows.Application.Current.Host.Source.AbsoluteUri);
            return $"{uri.Scheme}://{uri.Host}:{uri.Port}/";
        }

        public async Task<List<WeatherForecast>> GetWeatherForecastsAsync()
        {
            try
            {
                var forecasts = await _httpClient.GetFromJsonAsync<List<WeatherForecast>>("WeatherForecast");
                return forecasts ?? new List<WeatherForecast>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching weather data: {ex.Message}");
                return new List<WeatherForecast>();
            }
        }
    }
}
