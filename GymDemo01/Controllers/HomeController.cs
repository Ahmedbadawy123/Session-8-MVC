using GymDemo01.Models;
using GymSystemDemo.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GymDemo01.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnalyticalService analyticalService;

        public HomeController(ILogger<HomeController> logger , IAnalyticalService analyticalService)
        {
            _logger = logger;
            this.analyticalService = analyticalService;
        }

        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await analyticalService.GetAnalyticalDataAsync(ct);
            return View(result);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
