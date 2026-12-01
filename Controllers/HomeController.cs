using MediConnect.Data;
using MediConnect.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace MediConnect.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Consolidate hospital overview fields into one lightweight query to minimize cloud SQL roundtrips
            var hospitalSummary = await _context.Hospitals
                .AsNoTracking()
                .Select(h => new
                {
                    h.City,
                    h.AvailableBeds,
                    h.ICUAvailableBeds,
                    h.EmergencyAvailableBeds
                })
                .ToListAsync();

            ViewBag.TotalHospitals = hospitalSummary.Count;
            ViewBag.TotalAvailableBeds = hospitalSummary.Sum(h => h.AvailableBeds);
            ViewBag.TotalICUBeds = hospitalSummary.Sum(h => h.ICUAvailableBeds);
            ViewBag.TotalEmergencyBeds = hospitalSummary.Sum(h => h.EmergencyAvailableBeds);
            ViewBag.Cities = hospitalSummary
                .Select(h => h.City)
                .Where(c => !string.IsNullOrWhiteSpace(c))
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            ViewBag.TotalBloodUnits = await _context.BloodStocks.SumAsync(b => b.AvailableUnits);
            ViewBag.AvailableAmbulances = await _context.EmergencyResources.SumAsync(e => e.AvailableAmbulances);

            var topHospitals = await _context.Hospitals
                .Include(h => h.EmergencyResource)
                .OrderByDescending(h => h.AvailableBeds)
                .Take(6)
                .AsNoTracking()
                .ToListAsync();

            return View(topHospitals);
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
