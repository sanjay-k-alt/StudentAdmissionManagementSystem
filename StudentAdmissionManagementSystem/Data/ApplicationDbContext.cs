
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Student tables
        public DbSet<Student> Students { get; set; }

        // Academic tables
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }

        // Admission tables
        public DbSet<AdmissionApplication> AdmissionApplications { get; set; }
        public DbSet<ApplicationDocument> ApplicationDocuments { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Student>()
                .HasIndex(s => s.Email)
                .IsUnique();

            builder.Entity<Course>()
                .HasOne(c => c.Department)
                .WithMany(d => d.Courses)
                .HasForeignKey(c => c.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AdmissionApplication>()
                .HasOne(a => a.Student)
                .WithMany()
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<AdmissionApplication>()
                .HasOne(a => a.Course)
                .WithMany()
                .HasForeignKey(a => a.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<ApplicationDocument>()
                .HasOne(d => d.AdmissionApplication)
                .WithMany(a => a.Documents)
                .HasForeignKey(d => d.AdmissionApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
