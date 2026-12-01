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
            // Real-time aggregate data for public hospital resource overview
            ViewBag.TotalHospitals = await _context.Hospitals.CountAsync();
            ViewBag.TotalAvailableBeds = await _context.Hospitals.SumAsync(h => h.AvailableBeds);
            ViewBag.TotalICUBeds = await _context.Hospitals.SumAsync(h => h.ICUAvailableBeds);
            ViewBag.TotalEmergencyBeds = await _context.Hospitals.SumAsync(h => h.EmergencyAvailableBeds);
            ViewBag.TotalBloodUnits = await _context.BloodStocks.SumAsync(b => b.AvailableUnits);
            ViewBag.AvailableAmbulances = await _context.EmergencyResources.SumAsync(e => e.AvailableAmbulances);

            ViewBag.Cities = await _context.Hospitals
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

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
