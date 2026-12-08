
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ApplicationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? status)
        {
            var query = _context.AdmissionApplications
                .Include(a => a.Student)
                .Include(a => a.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(a => a.Status == status);
            }

            var applications = await query
                .OrderByDescending(a => a.AppliedAt)
                .AsNoTracking()
                .ToListAsync();

            ViewBag.SelectedStatus = status;

            return View(applications);
        }

        public async Task<IActionResult> Details(int id)
        {
            var application = await _context.AdmissionApplications
                .Include(a => a.Student)
                .Include(a => a.Course)
                    .ThenInclude(c => c!.Department)
                .Include(a => a.Documents)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
                return NotFound();

            return View(application);
        }

        public async Task<IActionResult> Review(int id)
        {
            var application = await _context.AdmissionApplications
                .Include(a => a.Student)
                .Include(a => a.Course)
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == id);

            return application == null ? NotFound() : View(application);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(
            int id, string status, string? remarks)
        {
            var allowedStatuses = new[] { "Pending", "Approved", "Rejected" };

            if (!allowedStatuses.Contains(status))
            {
                TempData["Error"] = "Invalid application status.";
                return RedirectToAction(nameof(Index));
            }

            var application = await _context.AdmissionApplications
                .FirstOrDefaultAsync(a => a.Id == id);

            if (application == null)
                return NotFound();

            application.Status = status;
            application.Remarks = remarks;

            await _context.SaveChangesAsync();

            TempData["Success"] =
                $"Application {application.ApplicationNumber} updated successfully.";

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
