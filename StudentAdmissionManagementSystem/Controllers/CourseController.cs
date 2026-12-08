using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;

namespace StudentAdmissionManagementSystem.Controllers
{
    public class CourseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CourseController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.Courses
                .Where(c => c.IsActive)
                .Include(c => c.Department)
                .AsNoTracking()
                .OrderBy(c => c.Name)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses
                .Include(c => c.Department)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
            return course == null ? NotFound() : View(course);
        }
    }
}
