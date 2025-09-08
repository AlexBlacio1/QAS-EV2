using F1DriversApp.Models;
using System.Net.Http;
using System.Net.Http.Json;

namespace F1DriversApp.Services
{
    public class DriverService
    {
        private readonly HttpClient _httpClient;

        public DriverService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<DriverResponse> GetDriversAsync(int limit = 30, int offset = 0)
        {
            var url = $"https://f1api.dev/api/drivers?limit={limit}&offset={offset}";
            return await _httpClient.GetFromJsonAsync<DriverResponse>(url);
        }

        public async Task<Driver> GetDriverByIdAsync(string driverId)
        {
            var response = await GetDriversAsync(100);
            return response.Drivers.FirstOrDefault(d => d.DriverId == driverId);
        }
    }
}
