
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
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var student = await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.UserId == userId);

            if (student == null)
                return NotFound("Student profile was not found.");

            var applications = await _context.AdmissionApplications
                .Where(a => a.StudentId == student.Id)
                .Include(a => a.Course)
                .OrderByDescending(a => a.AppliedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(new DashboardViewModel
            {
                StudentName = student.FullName,
                ApplicationCount = applications.Count,
                LatestApplication = applications.FirstOrDefault()
            });
        }
    }
}
