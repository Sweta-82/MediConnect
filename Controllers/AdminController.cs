using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MediConnect.Data;
using MediConnect.Models;

namespace MediConnect.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Comprehensive Admin Resource Dashboard
        public async Task<IActionResult> Index()
        {
            var model = new AdminDashboardViewModel();

            // Total users and hospitals
            model.TotalUsers = await _context.Users.CountAsync();
            model.TotalHospitals = await _context.Hospitals.CountAsync();

            // Hospitals list with related entities
            model.Hospitals = await _context.Hospitals
                .Include(h => h.BloodStocks)
                .Include(h => h.EmergencyResource)
                .OrderBy(h => h.HospitalName)
                .AsNoTracking()
                .ToListAsync();

            // Bed metrics
            model.TotalBeds = model.Hospitals.Sum(h => h.TotalBeds);
            model.TotalAvailableBeds = model.Hospitals.Sum(h => h.AvailableBeds);
            model.TotalOccupiedBeds = Math.Max(0, model.TotalBeds - model.TotalAvailableBeds);
            model.TotalGeneralAvailableBeds = model.Hospitals.Sum(h => h.GeneralAvailableBeds);
            model.TotalICUAvailableBeds = model.Hospitals.Sum(h => h.ICUAvailableBeds);
            model.TotalEmergencyAvailableBeds = model.Hospitals.Sum(h => h.EmergencyAvailableBeds);

            // Blood metrics
            var bloodStocks = await _context.BloodStocks.AsNoTracking().ToListAsync();
            model.TotalBloodUnits = bloodStocks.Sum(b => b.AvailableUnits);
            model.LowStockBloodCount = bloodStocks.Count(b => b.AvailableUnits > 0 && b.AvailableUnits <= 5);
            model.OutOfStockBloodCount = bloodStocks.Count(b => b.AvailableUnits == 0);

            foreach (var group in BloodStock.ValidBloodGroups)
            {
                model.BloodStockByGroup[group] = bloodStocks
                    .Where(b => b.BloodGroup == group)
                    .Sum(b => b.AvailableUnits);
            }

            // Emergency metrics
            var emergencyResources = await _context.EmergencyResources.AsNoTracking().ToListAsync();
            model.TotalAmbulances = emergencyResources.Sum(e => e.TotalAmbulances);
            model.AvailableAmbulances = emergencyResources.Sum(e => e.AvailableAmbulances);
            model.TotalOxygenCylinders = emergencyResources.Sum(e => e.OxygenCylindersTotal);
            model.AvailableOxygenCylinders = emergencyResources.Sum(e => e.OxygenCylindersAvailable);

            // Recent appointments
            model.RecentAppointments = await _context.Appointments
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.AppointmentDate)
                .Take(10)
                .AsNoTracking()
                .ToListAsync();

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
                return NotFound();

            if (appointment.Status == "Pending")
            {
                appointment.Status = "Approved";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Appointment approved.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reject(int id)
        {
            var appointment = await _context.Appointments.FindAsync(id);

            if (appointment == null)
                return NotFound();

            if (appointment.Status == "Pending")
            {
                appointment.Status = "Rejected";
                await _context.SaveChangesAsync();
                TempData["Success"] = "Appointment rejected.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
