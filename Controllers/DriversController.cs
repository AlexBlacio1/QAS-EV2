using F1DriversApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Linq;

namespace F1DriversApp.Controllers
{
    public class DriversController : Controller
    {
        private readonly HttpClient _httpClient;
        private const string ApiUrl = "https://f1api.dev/api/drivers";
        private const int PageSize = 10;

        public DriversController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            var response = await _httpClient.GetFromJsonAsync<DriverResponse>(ApiUrl);

            if (response == null || response.Drivers == null)
                return View(new List<Driver>());

            var drivers = response.Drivers;

            var pagedDrivers = drivers
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)System.Math.Ceiling(drivers.Count / (double)PageSize);

            return View(pagedDrivers);
        }

        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var response = await _httpClient.GetFromJsonAsync<DriverResponse>(ApiUrl);

            if (response == null || response.Drivers == null)
                return NotFound();

            var driver = response.Drivers.FirstOrDefault(d => d.DriverId == id);

            if (driver == null)
                return NotFound();

            return View(driver);
        }
    }
}
