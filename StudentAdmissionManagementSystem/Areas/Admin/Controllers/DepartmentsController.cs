
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DepartmentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Departments
        public async Task<IActionResult> Index()
        {
            var departments = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Courses)
                .OrderBy(d => d.Name)
                .ToListAsync();

            return View(departments);
        }

        // GET: Admin/Departments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Courses)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        // GET: Admin/Departments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Departments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Department department)
        {
            if (!ModelState.IsValid)
                return View(department);

            bool nameExists = await _context.Departments
                .AnyAsync(d => d.Name == department.Name);

            if (nameExists)
            {
                ModelState.AddModelError(
                    "Name", "This department already exists.");

                return View(department);
            }

            _context.Departments.Add(department);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Department added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Departments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _context.Departments.FindAsync(id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        // POST: Admin/Departments/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,Name,Description")] Department department)
        {
            if (id != department.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(department);

            bool nameExists = await _context.Departments
                .AnyAsync(d => d.Name == department.Name &&
                               d.Id != department.Id);

            if (nameExists)
            {
                ModelState.AddModelError(
                    "Name", "Another department already uses this name.");

                return View(department);
            }

            var existingDepartment =
                await _context.Departments.FindAsync(id);

            if (existingDepartment == null)
                return NotFound();

            existingDepartment.Name = department.Name;
            existingDepartment.Description = department.Description;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Department updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Departments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var department = await _context.Departments
                .AsNoTracking()
                .Include(d => d.Courses)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return NotFound();

            return View(department);
        }

        // POST: Admin/Departments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Courses)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (department == null)
                return NotFound();

            if (department.Courses.Any())
            {
                TempData["Error"] =
                    "This department has courses. Remove or reassign " +
                    "those courses before deleting the department.";

                return RedirectToAction(nameof(Index));
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Department deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
