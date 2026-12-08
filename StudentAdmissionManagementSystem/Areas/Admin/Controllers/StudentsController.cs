
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentModel = StudentAdmissionManagementSystem.Models.Student;

namespace StudentAdmissionManagementSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Admin/Students
        public async Task<IActionResult> Index()
        {
            var studentUserIds = _context.UserRoles
                .Where(userRole => _context.Roles.Any(role =>
                    role.Id == userRole.RoleId && role.Name == "Student"))
                .Select(userRole => userRole.UserId);

            var students = await _context.Students
                .Where(student => student.UserId != null &&
                                  studentUserIds.Contains(student.UserId))
                .AsNoTracking()
                .OrderBy(s => s.FullName)
                .ToListAsync();

            return View(students);
        }

        // GET: Admin/Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var studentUserIds = _context.UserRoles
                .Where(userRole => _context.Roles.Any(role =>
                    role.Id == userRole.RoleId && role.Name == "Student"))
                .Select(userRole => userRole.UserId);

            var student = await _context.Students
                .Where(s => s.UserId != null && studentUserIds.Contains(s.UserId))
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // GET: Admin/Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentModel student)
        {
            if (!ModelState.IsValid)
                return View(student);

            bool emailExists = await _context.Students
                .AnyAsync(s => s.Email == student.Email);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already registered."
                );

                return View(student);
            }

            _context.Students.Add(student);

            await _context.SaveChangesAsync();

            TempData["Success"] = "Student added successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Admin/Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("Id,FullName,Email,Phone,DateOfBirth,Gender,Address,City,State,PostalCode")]
            StudentModel student)
        {
            if (id != student.Id)
                return NotFound();

            if (!ModelState.IsValid)
                return View(student);

            bool emailExists = await _context.Students
                .AnyAsync(s => s.Email == student.Email && s.Id != id);

            if (emailExists)
            {
                ModelState.AddModelError(
                    "Email",
                    "This email is already used by another student."
                );

                return View(student);
            }

            var existingStudent = await _context.Students.FindAsync(id);

            if (existingStudent == null)
                return NotFound();

            existingStudent.FullName = student.FullName;
            existingStudent.Email = student.Email;
            existingStudent.Phone = student.Phone;
            existingStudent.DateOfBirth = student.DateOfBirth;
            existingStudent.Gender = student.Gender;
            existingStudent.Address = student.Address;
            existingStudent.City = student.City;
            existingStudent.State = student.State;
            existingStudent.PostalCode = student.PostalCode;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Student updated successfully.";

            return RedirectToAction(nameof(Index));
        }

        // GET: Admin/Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var student = await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound();

            return View(student);
        }

        // POST: Admin/Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
                return NotFound();

            _context.Students.Remove(student);

            try
            {
                await _context.SaveChangesAsync();

                TempData["Success"] = "Student deleted successfully.";
            }
            catch (DbUpdateException)
            {
                TempData["Error"] =
                    "This student is linked to admission applications. " +
                    "The student cannot be deleted.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
