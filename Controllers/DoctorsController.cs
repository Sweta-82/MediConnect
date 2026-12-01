
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MediConnect.Data;
using MediConnect.Models;

namespace MediConnect.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Everyone can view doctors
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Index(string searchString)
        {
            var doctors = _context.Doctors.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                doctors = doctors.Where(d =>
                    d.Name.Contains(searchString) ||
                    d.Specialization.Contains(searchString));
            }

            ViewBag.SearchString = searchString;

            return View(await doctors.ToListAsync());
        }

        // Only Admin can create
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (!ModelState.IsValid)
                return View(doctor);

            _context.Doctors.Add(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Only Admin can edit
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
                return NotFound();

            return View(doctor);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Doctor doctor)
        {
            if (id != doctor.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(doctor);

            var existingDoctor = await _context.Doctors.FindAsync(id);

            if (existingDoctor == null)
                return NotFound();

            existingDoctor.Name = doctor.Name;
            existingDoctor.Specialization = doctor.Specialization;
            existingDoctor.Hospital = doctor.Hospital;
            existingDoctor.ConsultationFee = doctor.ConsultationFee;
            existingDoctor.Availability = doctor.Availability;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // Only Admin can delete
        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);

            if (doctor == null)
                return NotFound();

            _context.Doctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
