using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MediConnect.Data;
using MediConnect.Models;

namespace MediConnect.Controllers
{
    public class HospitalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HospitalController(ApplicationDbContext context)
        {
            _context = context;
        }

        // View all hospitals with search & city filter
        [HttpGet]
        public async Task<IActionResult> Index(string? search, string? city)
        {
            var query = _context.Hospitals
                .Include(h => h.BloodStocks)
                .Include(h => h.EmergencyResource)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(h =>
                    h.HospitalName.ToLower().Contains(term) ||
                    h.Address.ToLower().Contains(term) ||
                    h.City.ToLower().Contains(term));
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                var cityTerm = city.Trim().ToLower();
                query = query.Where(h => h.City.ToLower() == cityTerm);
            }

            var hospitals = await query
                .OrderBy(h => h.HospitalName)
                .ToListAsync();

            ViewBag.Cities = await _context.Hospitals
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            ViewBag.CurrentSearch = search;
            ViewBag.CurrentCity = city;

            return View(hospitals);
        }

        // View hospital details (Beds, Blood Bank, Emergency Resources)
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.BloodStocks)
                .Include(h => h.EmergencyResource)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hospital == null)
            {
                return NotFound();
            }

            return View(hospital);
        }

        // Add Hospital - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Hospital
            {
                GeneralTotalBeds = 0,
                GeneralAvailableBeds = 0,
                ICUTotalBeds = 0,
                ICUAvailableBeds = 0,
                EmergencyTotalBeds = 0,
                EmergencyAvailableBeds = 0
            });
        }

        // Add Hospital - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Hospital hospital)
        {
            if (!ValidateBeds(hospital))
            {
                return View(hospital);
            }

            CalculateTotalBeds(hospital);
            hospital.CreatedAt = DateTime.UtcNow;
            hospital.LastUpdated = DateTime.UtcNow;

            // Automatically provision initial 8 blood stock categories
            foreach (var group in BloodStock.ValidBloodGroups)
            {
                hospital.BloodStocks.Add(new BloodStock
                {
                    BloodGroup = group,
                    AvailableUnits = 0,
                    LastUpdated = DateTime.UtcNow
                });
            }

            // Automatically provision initial emergency resource record
            hospital.EmergencyResource = new EmergencyResource
            {
                TotalAmbulances = 0,
                AvailableAmbulances = 0,
                OxygenCylindersTotal = 0,
                OxygenCylindersAvailable = 0,
                EmergencyHotline = hospital.ContactNumber ?? string.Empty,
                Has24HourEmergency = true,
                LastUpdated = DateTime.UtcNow
            };

            _context.Hospitals.Add(hospital);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Hospital '{hospital.HospitalName}' added successfully with bed, blood bank, and emergency tracking configured!";

            return RedirectToAction(nameof(Index));
        }

        // Edit Hospital - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var hospital = await _context.Hospitals.FindAsync(id);

            if (hospital == null)
            {
                return NotFound();
            }

            return View(hospital);
        }

        // Edit Hospital - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Hospital hospital)
        {
            if (id != hospital.Id)
            {
                return BadRequest();
            }

            if (!ValidateBeds(hospital))
            {
                return View(hospital);
            }

            var existingHospital = await _context.Hospitals.FindAsync(id);

            if (existingHospital == null)
            {
                return NotFound();
            }

            existingHospital.HospitalName = hospital.HospitalName.Trim();
            existingHospital.Address = hospital.Address.Trim();
            existingHospital.City = hospital.City.Trim();
            existingHospital.ContactNumber = hospital.ContactNumber?.Trim() ?? string.Empty;

            existingHospital.GeneralTotalBeds = hospital.GeneralTotalBeds;
            existingHospital.GeneralAvailableBeds = hospital.GeneralAvailableBeds;

            existingHospital.ICUTotalBeds = hospital.ICUTotalBeds;
            existingHospital.ICUAvailableBeds = hospital.ICUAvailableBeds;

            existingHospital.EmergencyTotalBeds = hospital.EmergencyTotalBeds;
            existingHospital.EmergencyAvailableBeds = hospital.EmergencyAvailableBeds;

            existingHospital.LastUpdated = DateTime.UtcNow;

            CalculateTotalBeds(existingHospital);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Hospital availability updated successfully!";

            return RedirectToAction(nameof(Index));
        }

        // Delete Hospital - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.BloodStocks)
                .Include(h => h.EmergencyResource)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == id);

            if (hospital == null)
            {
                return NotFound();
            }

            return View(hospital);
        }

        // Delete Hospital - POST
        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hospital = await _context.Hospitals.FindAsync(id);

            if (hospital == null)
            {
                return NotFound();
            }

            var name = hospital.HospitalName;
            _context.Hospitals.Remove(hospital);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Hospital '{name}' and all associated resources were deleted successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Validate bed counts
        private bool ValidateBeds(Hospital hospital)
        {
            if (hospital.GeneralTotalBeds < 0 ||
                hospital.GeneralAvailableBeds < 0 ||
                hospital.ICUTotalBeds < 0 ||
                hospital.ICUAvailableBeds < 0 ||
                hospital.EmergencyTotalBeds < 0 ||
                hospital.EmergencyAvailableBeds < 0)
            {
                ModelState.AddModelError("", "Bed counts cannot be negative.");
            }

            if (hospital.GeneralAvailableBeds > hospital.GeneralTotalBeds)
            {
                ModelState.AddModelError(nameof(hospital.GeneralAvailableBeds), "General available beds cannot exceed total general beds.");
            }

            if (hospital.ICUAvailableBeds > hospital.ICUTotalBeds)
            {
                ModelState.AddModelError(nameof(hospital.ICUAvailableBeds), "ICU available beds cannot exceed total ICU beds.");
            }

            if (hospital.EmergencyAvailableBeds > hospital.EmergencyTotalBeds)
            {
                ModelState.AddModelError(nameof(hospital.EmergencyAvailableBeds), "Emergency available beds cannot exceed total emergency beds.");
            }

            return ModelState.IsValid;
        }

        // Calculate overall beds
        private void CalculateTotalBeds(Hospital hospital)
        {
            hospital.TotalBeds =
                hospital.GeneralTotalBeds +
                hospital.ICUTotalBeds +
                hospital.EmergencyTotalBeds;

            hospital.AvailableBeds =
                hospital.GeneralAvailableBeds +
                hospital.ICUAvailableBeds +
                hospital.EmergencyAvailableBeds;
        }
    }
}
