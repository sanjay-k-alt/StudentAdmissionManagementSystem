
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;

namespace StudentAdmissionManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(
            DateTime? startDate, DateTime? endDate)
        {
            var query = _context.AdmissionApplications
                .Include(a => a.Student)
                .Include(a => a.Course)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(a => a.AppliedAt >= startDate.Value.Date);

            if (endDate.HasValue)
            {
                var exclusiveEndDate = endDate.Value.Date.AddDays(1);
                query = query.Where(a => a.AppliedAt < exclusiveEndDate);
            }

            var applications = await query
                .OrderByDescending(a => a.AppliedAt)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.TotalApplications = applications.Count;
            ViewBag.Approved = applications.Count(
                a => a.Status == "Approved");
            ViewBag.Pending = applications.Count(
                a => a.Status == "Pending");
            ViewBag.Rejected = applications.Count(
                a => a.Status == "Rejected");

            ViewBag.TotalStudents =
                await _context.Students.CountAsync();

            ViewBag.TotalCourses =
                await _context.Courses.CountAsync();

            ViewBag.FromDate = startDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = endDate?.ToString("yyyy-MM-dd");

            return View(applications);
        }
    }
}
