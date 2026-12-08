using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;

namespace StudentAdmissionManagementSystem.Controllers
{
    public class DepartmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DepartmentController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            return View(await _context.Departments
                .Include(d => d.Courses.Where(c => c.IsActive))
                .AsNoTracking()
                .OrderBy(d => d.Name)
                .ToListAsync());
        }

        public async Task<IActionResult> Details(int id)
        {
            var department = await _context.Departments
                .Include(d => d.Courses.Where(c => c.IsActive))
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.Id == id);
            return department == null ? NotFound() : View(department);
        }
    }
}
