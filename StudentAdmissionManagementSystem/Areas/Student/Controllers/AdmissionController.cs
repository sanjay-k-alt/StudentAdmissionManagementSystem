
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;
using StudentAdmissionManagementSystem.ViewModels;

namespace StudentAdmissionManagementSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class AdmissionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdmissionController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            return View(new AdmissionViewModel
            {
                Courses = _context.Courses
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Name)
                    .AsNoTracking()
                    .ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(AdmissionViewModel model)
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return NotFound("Student profile was not found.");

            if (!await _context.Courses.AnyAsync(c => c.Id == model.CourseId && c.IsActive))
                ModelState.AddModelError(nameof(model.CourseId), "Select an active course.");

            if (!ModelState.IsValid)
            {
                model.Courses = await _context.Courses
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Name)
                    .AsNoTracking()
                    .ToListAsync();
                return View(model);
            }

            var hasPendingApplication = await _context.AdmissionApplications
                .AnyAsync(a => a.StudentId == student.Id && a.Status == "Pending");
            if (hasPendingApplication)
            {
                TempData["Error"] = "You already have a pending application.";
                return RedirectToAction(nameof(Index));
            }

            _context.AdmissionApplications.Add(new AdmissionApplication
            {
                StudentId = student.Id,
                CourseId = model.CourseId,
                AcademicQualification = model.AcademicQualification,
                PreviousSchool = model.PreviousSchool,
                BoardName = model.BoardName,
                Percentage = model.Percentage,
                Status = "Pending"
            });
            student.FullName = model.FullName;
            student.DateOfBirth = model.DateOfBirth;
            student.Gender = model.Gender;
            student.Phone = model.Phone;
            student.Address = model.Address;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Admission application submitted successfully.";
            return RedirectToAction("Index", "Applications");
        }
    }
}
