using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.Areas.Student.Controllers
{
    [Area("Student")]
    [Authorize(Roles = "Student")]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ApplicationsController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var studentId = await GetStudentIdAsync();
            if (studentId == null)
                return NotFound("Student profile was not found.");

            var applications = await _context.AdmissionApplications
                .Where(a => a.StudentId == studentId)
                .Include(a => a.Course)
                .OrderByDescending(a => a.AppliedAt)
                .AsNoTracking()
                .ToListAsync();

            return View(applications);
        }

        public async Task<IActionResult> Details(int id)
        {
            var studentId = await GetStudentIdAsync();
            var application = await _context.AdmissionApplications
                .Where(a => a.Id == id && a.StudentId == studentId)
                .Include(a => a.Course)
                    .ThenInclude(c => c!.Department)
                .Include(a => a.Documents)
                .AsNoTracking()
                .FirstOrDefaultAsync();

            return application == null ? NotFound() : View(application);
        }

        private async Task<int?> GetStudentIdAsync()
        {
            var userId = _userManager.GetUserId(User);
            return await _context.Students
                .Where(s => s.UserId == userId)
                .Select(s => (int?)s.Id)
                .FirstOrDefaultAsync();
        }
    }
}
