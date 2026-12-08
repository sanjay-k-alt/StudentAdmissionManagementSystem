
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;

namespace StudentAdmissionManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var studentUserIds = _context.UserRoles
                .Where(userRole => _context.Roles.Any(role =>
                    role.Id == userRole.RoleId && role.Name == "Student"))
                .Select(userRole => userRole.UserId);

            ViewBag.TotalStudents =
                await _context.Students
                    .CountAsync(student => student.UserId != null &&
                                           studentUserIds.Contains(student.UserId));

            ViewBag.TotalCourses =
                await _context.Courses.CountAsync();

            ViewBag.TotalDepartments =
                await _context.Departments.CountAsync();

            ViewBag.TotalApplications =
                await _context.AdmissionApplications.CountAsync();

            ViewBag.ApprovedApplications =
                await _context.AdmissionApplications
                    .CountAsync(a => a.Status == "Approved");

            ViewBag.PendingApplications =
                await _context.AdmissionApplications
                    .CountAsync(a => a.Status == "Pending");

            ViewBag.RejectedApplications =
                await _context.AdmissionApplications
                    .CountAsync(a => a.Status == "Rejected");

            var firstMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1).AddMonths(-5);
            var trendApplications = await _context.AdmissionApplications
                .ToListAsync();

            ViewBag.TrendLabels = Enumerable.Range(0, 6)
                .Select(offset => firstMonth.AddMonths(offset).ToString("MMM"))
                .ToList();

            ViewBag.TrendValues = Enumerable.Range(0, 6)
                .Select(offset =>
                {
                    var month = firstMonth.AddMonths(offset);
                    return trendApplications.Count(application =>
                        application.AppliedAt.Year == month.Year &&
                        application.AppliedAt.Month == month.Month);
                })
                .ToList();

            ViewBag.RecentApplications =
                await _context.AdmissionApplications
                    .Include(a => a.Student)
                    .Include(a => a.Course)
                    .OrderByDescending(a => a.AppliedAt)
                    .Take(5)
                    .AsNoTracking()
                    .ToListAsync();

            return View();
        }
    }
}
