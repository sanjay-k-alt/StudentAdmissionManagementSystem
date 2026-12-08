using System.ComponentModel.DataAnnotations;

namespace StudentAdmissionManagementSystem.ViewModels
{
    public class StudentProfileViewModel
    {
        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;
        [Phone, StringLength(20)]
        public string? Phone { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string EnrollmentNumber { get; set; } = string.Empty;
        public string? CourseName { get; set; }
        public string? DepartmentName { get; set; }
    }
}
