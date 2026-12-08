
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Data;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.Services
{
    public class ApplicationService
    {
        private readonly ApplicationDbContext _context;

        public ApplicationService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Get all admission applications
        public async Task<List<AdmissionApplication>> GetAllAsync()
        {
            return await _context.AdmissionApplications
                .AsNoTracking()
                .ToListAsync();
        }

        // Get application by ID
        public async Task<AdmissionApplication?> GetByIdAsync(int id)
        {
            return await _context.AdmissionApplications
                .FindAsync(id);
        }

        // Add new application
        public async Task AddAsync(AdmissionApplication application)
        {
            await _context.AdmissionApplications.AddAsync(application);
            await _context.SaveChangesAsync();
        }

        // Update application
        public async Task UpdateAsync(AdmissionApplication application)
        {
            _context.Entry(application).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        // Delete application
        public async Task DeleteAsync(int id)
        {
            var application = await _context.AdmissionApplications
                .FindAsync(id);

            if (application == null)
                throw new KeyNotFoundException("Application not found.");

            _context.AdmissionApplications.Remove(application);
            await _context.SaveChangesAsync();
        }
    }
}
