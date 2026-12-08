using System.ComponentModel.DataAnnotations;
using StudentAdmissionManagementSystem.Models;

namespace StudentAdmissionManagementSystem.ViewModels
{
    public class AdmissionViewModel
    {
        [Required]
        public int CourseId { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [StringLength(20)]
        public string? Gender { get; set; }

        [Phone, StringLength(20)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [StringLength(100)]
        public string? AcademicQualification { get; set; }

        [StringLength(100)]
        public string? PreviousSchool { get; set; }

        [StringLength(100)]
        public string? BoardName { get; set; }

        [Range(0, 100)]
        public decimal? Percentage { get; set; }

        public IReadOnlyList<Course> Courses { get; set; } = [];
    }
}
