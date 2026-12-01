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

            // Blood bank totals per group (real database counts across all 8 groups)
            var bloodTotals = await _context.BloodStocks
                .AsNoTracking()
                .GroupBy(b => b.BloodGroup)
                .Select(g => new { Group = g.Key, Units = g.Sum(x => x.AvailableUnits) })
                .ToListAsync();

            var bloodMap = BloodStock.ValidBloodGroups.ToDictionary(g => g, _ => 0);
            foreach (var item in bloodTotals)
            {
                if (bloodMap.ContainsKey(item.Group))
                {
                    bloodMap[item.Group] = item.Units;
                }
            }

            ViewBag.BloodStockByGroup = bloodMap;
            ViewBag.TotalBloodUnits = bloodMap.Values.Sum();

            // Emergency resource fleet & oxygen totals
            var emergencySummary = await _context.EmergencyResources
                .AsNoTracking()
                .Select(e => new
                {
                    e.AvailableAmbulances,
                    e.TotalAmbulances,
                    e.OxygenCylindersAvailable,
                    e.OxygenCylindersTotal
                })
                .ToListAsync();

            ViewBag.AvailableAmbulances = emergencySummary.Sum(e => e.AvailableAmbulances);
            ViewBag.TotalAmbulances = emergencySummary.Sum(e => e.TotalAmbulances);
            ViewBag.AvailableOxygen = emergencySummary.Sum(e => e.OxygenCylindersAvailable);
            ViewBag.TotalOxygen = emergencySummary.Sum(e => e.OxygenCylindersTotal);

            // Featured hospitals & doctors directly from database
            var topHospitals = await _context.Hospitals
                .Include(h => h.EmergencyResource)
                .OrderByDescending(h => h.AvailableBeds)
                .Take(4)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.FeaturedDoctors = await _context.Doctors
                .AsNoTracking()
                .OrderBy(d => d.Id)
                .Take(4)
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
