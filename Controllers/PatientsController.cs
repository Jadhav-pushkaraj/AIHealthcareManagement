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
    public class PatientsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PatientsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Patients
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Patients.Include(p => p.User);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Patients/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.PatientId == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // GET: Patients/Create
        public IActionResult Create()
        {
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId");
            return View();
        }

        // POST: Patients/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
    [Bind("PatientId,UserId,FullName,DateOfBirth,Gender,BloodGroup,Address,Allergies,ChronicConditions,EmergencyContactName,EmergencyContactPhone,CreatedAt")]
    Patient patient)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    foreach (var err in error.Value.Errors)
                    {
                        Console.WriteLine($"FIELD: {error.Key} | ERROR: {err.ErrorMessage}");
                    }
                }

                ViewData["UserId"] = new SelectList(
                    _context.Users,
                    "UserId",
                    "UserId",
                    patient.UserId
                );

                return View(patient);
            }

            patient.CreatedAt = DateTime.Now;

            _context.Add(patient);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Patients/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients.FindAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", patient.UserId);
            return View(patient);
        }

        // POST: Patients/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientId,UserId,FullName,DateOfBirth,Gender,BloodGroup,Address,Allergies,ChronicConditions,EmergencyContactName,EmergencyContactPhone,CreatedAt")] Patient patient)
        {
            if (id != patient.PatientId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patient);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExists(patient.PatientId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["UserId"] = new SelectList(_context.Users, "UserId", "UserId", patient.UserId);
            return View(patient);
        }

        // GET: Patients/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patient = await _context.Patients
                .Include(p => p.User)
                .FirstOrDefaultAsync(m => m.PatientId == id);
            if (patient == null)
            {
                return NotFound();
            }

            return View(patient);
        }

        // POST: Patients/Delete/5
// POST: Patients/Delete/5
[HttpPost, ActionName("Delete")]
[ValidateAntiForgeryToken]
public async Task<IActionResult> DeleteConfirmed(int id)
{
    var patient = await _context.Patients
        .Include(p => p.User)
        .FirstOrDefaultAsync(p => p.PatientId == id);

    if (patient != null)
    {
        // 1. Remove related medical records
        var medicalRecords = _context.MedicalRecords.Where(m => m.PatientId == id);
        _context.MedicalRecords.RemoveRange(medicalRecords);

        // 2. Remove related AI symptom assessments
        var assessments = _context.AisymptomAssessments.Where(a => a.PatientId == id);
        _context.AisymptomAssessments.RemoveRange(assessments);

        // 3. Remove related appointments
        var appointments = _context.Appointments.Where(a => a.PatientId == id);
        _context.Appointments.RemoveRange(appointments);

        // 4. Finally remove the patient profile safely
        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
    }

    return RedirectToAction(nameof(Index));
}

        private bool PatientExists(int id)
        {
            return _context.Patients.Any(e => e.PatientId == id);
        }
    }
}
