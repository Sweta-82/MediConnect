using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MediConnect.Data;
using MediConnect.Models;

namespace MediConnect.Controllers
{
    public class BloodBankController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BloodBankController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Public Blood Bank Search: Search hospitals with stock for selected blood group
        [HttpGet]
        public async Task<IActionResult> Index(string? bloodGroup, string? city)
        {
            var query = _context.BloodStocks
                .Include(b => b.Hospital)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(bloodGroup))
            {
                var bg = bloodGroup.Trim().ToUpperInvariant();
                query = query.Where(b => b.BloodGroup == bg);
            }

            if (!string.IsNullOrWhiteSpace(city))
            {
                var c = city.Trim().ToLower();
                query = query.Where(b => b.Hospital != null && b.Hospital.City.ToLower() == c);
            }

            var stocks = await query
                .OrderByDescending(b => b.AvailableUnits)
                .ThenBy(b => b.Hospital!.HospitalName)
                .ToListAsync();

            ViewBag.SelectedBloodGroup = bloodGroup?.Trim().ToUpperInvariant() ?? string.Empty;
            ViewBag.SelectedCity = city?.Trim() ?? string.Empty;
            ViewBag.ValidBloodGroups = BloodStock.ValidBloodGroups;

            ViewBag.Cities = await _context.Hospitals
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            // Overall stats
            ViewBag.TotalUnits = await _context.BloodStocks.SumAsync(b => b.AvailableUnits);
            ViewBag.LowStockCount = await _context.BloodStocks.CountAsync(b => b.AvailableUnits > 0 && b.AvailableUnits <= 5);
            ViewBag.OutOfStockCount = await _context.BloodStocks.CountAsync(b => b.AvailableUnits == 0);

            return View(stocks);
        }

        // View stock for a specific hospital
        [HttpGet]
        public async Task<IActionResult> HospitalStock(int hospitalId)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.BloodStocks)
                .AsNoTracking()
                .FirstOrDefaultAsync(h => h.Id == hospitalId);

            if (hospital == null)
            {
                return NotFound();
            }

            // Ensure all 8 groups exist in memory if not yet created
            EnsureDefaultStocks(hospital);

            return View(hospital);
        }

        // Admin: Manage Blood Stock - GET
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> ManageStock(int hospitalId)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.BloodStocks)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);

            if (hospital == null)
            {
                return NotFound();
            }

            // Ensure all 8 groups are seeded in the database
            bool modified = false;
            foreach (var group in BloodStock.ValidBloodGroups)
            {
                if (!hospital.BloodStocks.Any(b => b.BloodGroup == group))
                {
                    hospital.BloodStocks.Add(new BloodStock
                    {
                        BloodGroup = group,
                        AvailableUnits = 0,
                        LastUpdated = DateTime.UtcNow
                    });
                    modified = true;
                }
            }

            if (modified)
            {
                await _context.SaveChangesAsync();
            }

            return View(hospital);
        }

        // Admin: Manage Blood Stock - POST
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStock(int hospitalId, Dictionary<string, int> units)
        {
            var hospital = await _context.Hospitals
                .Include(h => h.BloodStocks)
                .FirstOrDefaultAsync(h => h.Id == hospitalId);

            if (hospital == null)
            {
                return NotFound();
            }

            foreach (var group in BloodStock.ValidBloodGroups)
            {
                if (units.TryGetValue(group, out int unitCount))
                {
                    if (unitCount < 0)
                    {
                        ModelState.AddModelError("", $"Blood units for {group} cannot be negative.");
                        return View("ManageStock", hospital);
                    }

                    var existing = hospital.BloodStocks.FirstOrDefault(b => b.BloodGroup == group);
                    if (existing != null)
                    {
                        existing.AvailableUnits = unitCount;
                        existing.LastUpdated = DateTime.UtcNow;
                    }
                    else
                    {
                        hospital.BloodStocks.Add(new BloodStock
                        {
                            BloodGroup = group,
                            AvailableUnits = unitCount,
                            LastUpdated = DateTime.UtcNow
                        });
                    }
                }
            }

            hospital.LastUpdated = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Blood stock for '{hospital.HospitalName}' was updated successfully!";

            return RedirectToAction(nameof(HospitalStock), new { hospitalId });
        }

        private static void EnsureDefaultStocks(Hospital hospital)
        {
            foreach (var group in BloodStock.ValidBloodGroups)
            {
                if (!hospital.BloodStocks.Any(b => b.BloodGroup == group))
                {
                    hospital.BloodStocks.Add(new BloodStock
                    {
                        HospitalId = hospital.Id,
                        BloodGroup = group,
                        AvailableUnits = 0,
                        LastUpdated = hospital.LastUpdated
                    });
                }
            }
        }
    }
}
