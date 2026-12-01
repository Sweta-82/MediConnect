using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using MediConnect.Data;
using MediConnect.Models;
using System.Security.Claims;

namespace MediConnect.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Book(int doctorId)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);

            if (doctor == null)
                return NotFound();

            var appointment = new Appointment
            {
                DoctorId = doctorId,
                AppointmentDate = DateTime.Now.AddDays(1)
            };

            ViewBag.DoctorName = doctor.Name;

            return View(appointment);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out int userId))
            {
                return Unauthorized();
            }

            var appointments = await _context.Appointments
                .Include(a => a.Doctor)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();

            return View(appointments);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Book(int doctorId, DateTime appointmentDate)
        {
            var doctor = await _context.Doctors.FindAsync(doctorId);

            if (doctor == null)
                return NotFound();

            if (appointmentDate <= DateTime.Now)
            {
                ModelState.AddModelError("", "Choose a future date and time.");
                ViewBag.DoctorName = doctor.Name;

                return View(new Appointment
                {
                    DoctorId = doctorId,
                    AppointmentDate = appointmentDate
                });
            }

            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(idClaim, out int userId))
            {
                return Unauthorized();
            }

            var appointment = new Appointment
            {
                UserId = userId,
                DoctorId = doctorId,
                AppointmentDate = appointmentDate,
                Status = "Pending"
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Appointment requested with Dr. {doctor.Name} for {appointmentDate:f}.";

            return RedirectToAction(nameof(Index));
        }
    }
}
