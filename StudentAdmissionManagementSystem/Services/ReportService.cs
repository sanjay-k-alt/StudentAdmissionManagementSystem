
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;

namespace StudentAdmissionManagementSystem.Services
{
    public class ReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalStudentsAsync()
        {
            return await _context.Students.CountAsync();
        }

        public async Task<int> GetTotalCoursesAsync()
        {
            return await _context.Courses.CountAsync();
        }

        public async Task<int> GetTotalDepartmentsAsync()
        {
            return await _context.Departments.CountAsync();
        }

        public async Task<int> GetTotalApplicationsAsync()
        {
            return await _context.AdmissionApplications.CountAsync();
        }

        public async Task<DashboardReport> GetDashboardReportAsync()
        {
            return new DashboardReport
            {
                TotalStudents = await GetTotalStudentsAsync(),
                TotalCourses = await GetTotalCoursesAsync(),
                TotalDepartments = await GetTotalDepartmentsAsync(),
                TotalApplications = await GetTotalApplicationsAsync()
            };
        }
    }

    public class DashboardReport
    {
        public int TotalStudents { get; set; }
        public int TotalCourses { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalApplications { get; set; }
    }
}
