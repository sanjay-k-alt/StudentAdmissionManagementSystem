using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;
using StudentAdmissionManagementSystem.ViewModels;
using StudentModel = StudentAdmissionManagementSystem.Models.Student;

namespace StudentAdmissionManagementSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class ProfileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var profile = await GetProfileAsync(createIfMissing: true);
            return profile == null ? NotFound() : View(profile);
        }

        [HttpGet]
        public async Task<IActionResult> Edit()
        {
            var profile = await GetProfileAsync(createIfMissing: true);
            return profile == null ? NotFound() : View(profile);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var student = await GetStudentAsync(createIfMissing: true);
            if (student == null)
                return NotFound();

            student.FullName = model.FullName;
            student.Email = model.Email;
            student.Phone = model.Phone;
            student.DateOfBirth = model.DateOfBirth;
            student.Gender = model.Gender;
            student.Address = model.Address;
            student.City = model.City;
            student.State = model.State;
            student.PostalCode = model.PostalCode;
            await _context.SaveChangesAsync();

            var user = await _userManager.GetUserAsync(User);
            if (user != null)
            {
                user.FullName = model.FullName;
                user.PhoneNumber = model.Phone;
                await _userManager.UpdateAsync(user);
            }

            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        private async Task<StudentModel?> GetStudentAsync(bool createIfMissing = false)
        {
            var userId = _userManager.GetUserId(User);
            if (string.IsNullOrWhiteSpace(userId))
                return null;

            var student = await _context.Students.FirstOrDefaultAsync(s => s.UserId == userId);
            if (student != null || !createIfMissing)
                return student;

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return null;

            student = new StudentModel
            {
                FullName = string.IsNullOrWhiteSpace(user.FullName) ? user.UserName ?? "Student" : user.FullName,
                Email = user.Email ?? string.Empty,
                Phone = user.PhoneNumber,
                UserId = user.Id
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        private async Task<StudentProfileViewModel?> GetProfileAsync(bool createIfMissing = false)
        {
            var student = await GetStudentAsync(createIfMissing);
            if (student == null)
                return null;

            var latestApplication = await _context.AdmissionApplications
                .Where(application => application.StudentId == student.Id)
                .Include(application => application.Course)
                    .ThenInclude(course => course.Department)
                .OrderByDescending(application => application.AppliedAt)
                .FirstOrDefaultAsync();

            return new StudentProfileViewModel
            {
                FullName = student.FullName, Email = student.Email, Phone = student.Phone,
                DateOfBirth = student.DateOfBirth, Gender = student.Gender, Address = student.Address,
                City = student.City, State = student.State, PostalCode = student.PostalCode,
                EnrollmentNumber = latestApplication?.ApplicationNumber ?? $"STU-{student.Id:000000}",
                CourseName = latestApplication?.Course?.Name,
                DepartmentName = latestApplication?.Course?.Department?.Name
            };
        }
    }
}
