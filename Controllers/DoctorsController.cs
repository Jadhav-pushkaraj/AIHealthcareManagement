using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using AIHealthcareManagement.Models;

namespace AIHealthcareManagement.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DoctorsController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Doctors.Include(d => d.User);
            return View(await applicationDbContext.ToListAsync());
        }

        
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(m => m.DoctorId == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        
public IActionResult Create()
{
    var assignedUserIds = _context.Doctors.Select(d => d.UserId).ToList();
    
    if (!_context.Users.Any(u => !assignedUserIds.Contains(u.UserId)))
    {
        _context.Users.Add(new User
        {
            Username = "doctor_user_" + new Random().Next(100, 999),
            Email = $"doctor_{new Random().Next(1000, 9999)}@test.com",
            PasswordHash = "hash123",
            RoleId = 1,
            IsActive = true,
            IsEmailVerified = true,
            CreatedAt = DateTime.Now
        });
        _context.SaveChanges();
        
        
        assignedUserIds = _context.Doctors.Select(d => d.UserId).ToList();
    }

    var availableUsers = _context.Users
        .Where(u => !assignedUserIds.Contains(u.UserId))
        .ToList();

    ViewData["UserId"] = new SelectList(availableUsers, "UserId", "Username");
    return View(new Doctor());
}

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("UserId,FullName,Specialization,Qualification,LicenseNumber,YearsOfExperience,ConsultationFee,IsVerified")]
            Doctor doctor)
        {
            
            doctor.CreatedAt = DateTime.Now;

            
            ModelState.Remove("User");

            if (!ModelState.IsValid)
            {
                var assignedUserIds = _context.Doctors.Select(d => d.UserId).ToList();
                var availableUsers = _context.Users
                    .Where(u => !assignedUserIds.Contains(u.UserId))
                    .ToList();

                ViewData["UserId"] = new SelectList(availableUsers, "UserId", "Username", doctor.UserId);
                return View(doctor);
            }

            try
            {
                _context.Doctors.Add(doctor);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error saving doctor: " + ex.Message);
                
                var assignedUserIds = _context.Doctors.Select(d => d.UserId).ToList();
                var availableUsers = _context.Users
                    .Where(u => !assignedUserIds.Contains(u.UserId))
                    .ToList();

                ViewData["UserId"] = new SelectList(availableUsers, "UserId", "Username", doctor.UserId);
                return View(doctor);
            }
        }

        
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "Username", doctor.UserId);
            return View(doctor);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("DoctorId,UserId,FullName,Specialization,Qualification,LicenseNumber,YearsOfExperience,ConsultationFee,IsVerified,CreatedAt")]
            Doctor doctor)
        {
            if (id != doctor.DoctorId)
            {
                return NotFound();
            }

            ModelState.Remove("User");

            if (!ModelState.IsValid)
            {
                ViewData["UserId"] = new SelectList(
                    _context.Users,
                    "UserId",
                    "Username",
                    doctor.UserId
                );

                return View(doctor);
            }

            try
            {
                _context.Update(doctor);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DoctorExists(doctor.DoctorId))
                {
                    return NotFound();
                }

                throw;
            }
        }

        
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.User)
                .FirstOrDefaultAsync(m => m.DoctorId == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        

public async Task<IActionResult> DeleteConfirmed(int id)
{
    var doctor = await _context.Doctors
        .Include(d => d.User)
        .FirstOrDefaultAsync(d => d.DoctorId == id);

    if (doctor != null)
    {
        var appointments = _context.Appointments.Where(a => a.DoctorId == id);
        _context.Appointments.RemoveRange(appointments);

        var medicalRecords = _context.MedicalRecords.Where(m => m.DoctorId == id);
        _context.MedicalRecords.RemoveRange(medicalRecords);

        _context.Doctors.Remove(doctor);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction(nameof(Index));
}

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.DoctorId == id);
        }
    }
}