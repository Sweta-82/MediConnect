using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MediConnect.Data;
using MediConnect.Models;

namespace MediConnect.Controllers
{
    public class EmergencyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmergencyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public Emergency Resource Finder
        [HttpGet]
        public async Task<IActionResult> Index(string? city, bool? ambulanceOnly, bool? oxygenOnly, bool? icuOnly)
        {
            var query = _context.Hospitals
                .Include(h => h.EmergencyResource)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
            {
                var c = city.Trim().ToLower();
                query = query.Where(h => h.City.ToLower() == c);
            }

            if (ambulanceOnly == true)
            {
                query = query.Where(h => h.EmergencyResource != null && h.EmergencyResource.AvailableAmbulances > 0);
            }

            if (oxygenOnly == true)
            {
                query = query.Where(h => h.EmergencyResource != null && h.EmergencyResource.OxygenCylindersAvailable > 0);
            }

            if (icuOnly == true)
            {
                query = query.Where(h => h.ICUAvailableBeds > 0);
            }

            var hospitals = await query
                .OrderByDescending(h => h.EmergencyResource != null ? h.EmergencyResource.AvailableAmbulances : 0)
                .ThenByDescending(h => h.EmergencyAvailableBeds)
                .ToListAsync();

            ViewBag.Cities = await _context.Hospitals
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.SelectedCity = city ?? string.Empty;
            ViewBag.AmbulanceOnly = ambulanceOnly == true;
            ViewBag.OxygenOnly = oxygenOnly == true;
            ViewBag.IcuOnly = icuOnly == true;

            // Aggregated Emergency Totals
            ViewBag.TotalAmbulances = await _context.EmergencyResources.SumAsync(e => e.TotalAmbulances);
            ViewBag.AvailableAmbulances = await _context.EmergencyResources.SumAsync(e => e.AvailableAmbulances);
            ViewBag.TotalOxygen = await _context.EmergencyResources.SumAsync(e => e.OxygenCylindersTotal);
            ViewBag.AvailableOxygen = await _context.EmergencyResources.SumAsync(e => e.OxygenCylindersAvailable);
            ViewBag.AvailableICUBeds = await _context.Hospitals.SumAsync(h => h.ICUAvailableBeds);
            ViewBag.AvailableEmergencyBeds = await _context.Hospitals.SumAsync(h => h.EmergencyAvailableBeds);

            return View(hospitals);
        }

        // Admin: Manage Emergency Resources - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Manage(int hospitalId)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.EmergencyResource)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);

            if (hospital == null)
            {
                return NotFound();
            }

            if (hospital.EmergencyResource == null)
            {
                hospital.EmergencyResource = new EmergencyResource
                {
                    HospitalId = hospital.Id,
                    TotalAmbulances = 0,
                    AvailableAmbulances = 0,
                    OxygenCylindersTotal = 0,
                    OxygenCylindersAvailable = 0,
                    EmergencyHotline = hospital.ContactNumber ?? string.Empty,
                    Has24HourEmergency = true,
                    LastUpdated = DateTime.UtcNow
                };

                _context.EmergencyResources.Add(hospital.EmergencyResource);
                await _context.SaveChangesAsync();
            }

            return View(hospital);
        }

        // Admin: Manage Emergency Resources - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(int hospitalId, EmergencyResource resource)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.EmergencyResource)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);

            if (hospital == null)
            {
                return NotFound();
            }

            if (resource.TotalAmbulances < 0 || resource.AvailableAmbulances < 0)
            {
                ModelState.AddModelError("", "Ambulance counts cannot be negative.");
            }

            if (resource.AvailableAmbulances > resource.TotalAmbulances)
            {
                ModelState.AddModelError(nameof(resource.AvailableAmbulances), "Available ambulances cannot exceed total ambulances.");
            }

            if (resource.OxygenCylindersTotal < 0 || resource.OxygenCylindersAvailable < 0)
            {
                ModelState.AddModelError("", "Oxygen cylinder counts cannot be negative.");
            }

            if (resource.OxygenCylindersAvailable > resource.OxygenCylindersTotal)
            {
                ModelState.AddModelError(nameof(resource.OxygenCylindersAvailable), "Available oxygen cylinders cannot exceed total oxygen cylinders.");
            }

            if (!ModelState.IsValid)
            {
                hospital.EmergencyResource = resource;
                return View("Manage", hospital);
            }

            if (hospital.EmergencyResource == null)
            {
                resource.HospitalId = hospitalId;
                resource.LastUpdated = DateTime.UtcNow;
                _context.EmergencyResources.Add(resource);
            }
            else
            {
                hospital.EmergencyResource.TotalAmbulances = resource.TotalAmbulances;
                hospital.EmergencyResource.AvailableAmbulances = resource.AvailableAmbulances;
                hospital.EmergencyResource.OxygenCylindersTotal = resource.OxygenCylindersTotal;
                hospital.EmergencyResource.OxygenCylindersAvailable = resource.OxygenCylindersAvailable;
                hospital.EmergencyResource.EmergencyHotline = resource.EmergencyHotline?.Trim() ?? string.Empty;
                hospital.EmergencyResource.Has24HourEmergency = resource.Has24HourEmergency;
                hospital.EmergencyResource.LastUpdated = DateTime.UtcNow;
            }

            hospital.LastUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Emergency resources for '{hospital.HospitalName}' updated successfully!";

            return RedirectToAction("Details", "Hospital", new { id = hospitalId });
        }
    }
}
