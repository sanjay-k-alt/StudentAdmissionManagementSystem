
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class CoursesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CoursesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Courses
        public async Task<IActionResult> Index()
        {
            var courses = await _context.Courses
                .Include(c => c.Department)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(courses);
        }

        // GET: Admin/Courses/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses
                .Include(c => c.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // GET: Admin/Courses/Create
        public async Task<IActionResult> Create()
        {
            await LoadDepartmentsAsync();
            return View();
        }

        // POST: Admin/Courses/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Course course)
        {
            course.Department = null;

            if (!await _context.Departments
                .AnyAsync(d => d.Id == course.DepartmentId))
            {
                ModelState.AddModelError(
                    "DepartmentId", "Please select a valid department.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(course.DepartmentId);
                return View(course);
            }

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Course added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Courses/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            await LoadDepartmentsAsync(course.DepartmentId);

            return View(course);
        }

        // POST: Admin/Courses/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Course course)
        {
            if (id != course.Id)
                return NotFound();

            course.Department = null;

            if (!await _context.Departments
                .AnyAsync(d => d.Id == course.DepartmentId))
            {
                ModelState.AddModelError(
                    "DepartmentId", "Please select a valid department.");
            }

            if (!ModelState.IsValid)
            {
                await LoadDepartmentsAsync(course.DepartmentId);
                return View(course);
            }

            var existingCourse = await _context.Courses.FindAsync(id);

            if (existingCourse == null)
                return NotFound();

            existingCourse.Name = course.Name;
            existingCourse.Duration = course.Duration;
            existingCourse.Seats = course.Seats;
            existingCourse.Fees = course.Fees;
            existingCourse.DepartmentId = course.DepartmentId;
            existingCourse.IsActive = course.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Course updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Courses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var course = await _context.Courses
                .Include(c => c.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
                return NotFound();

            return View(course);
        }

        // POST: Admin/Courses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            try
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Course deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "This course may be linked to admission applications. " +
                    "Deactivate it instead of deleting it.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Activate / Deactivate course
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
                return NotFound();

            course.IsActive = !course.IsActive;

            await _context.SaveChangesAsync();

            TempData["Success"] = course.IsActive
                ? "Course activated successfully."
                : "Course deactivated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // Load department dropdown
        private async Task LoadDepartmentsAsync(int? selectedDepartmentId = null)
        {
            var departments = await _context.Departments
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync();

            ViewBag.DepartmentId = new SelectList(
                departments,
                "Id",
                "Name",
                selectedDepartmentId
            );
        }
    }
}
