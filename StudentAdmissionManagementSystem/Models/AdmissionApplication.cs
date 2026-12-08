
using System.ComponentModel.DataAnnotations;

namespace StudentAdmissionManagementSystem.Models
{
    public class AdmissionApplication
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string ApplicationNumber { get; set; }
            = Guid.NewGuid().ToString("N")[..12].ToUpper();

        [Required]
        public int StudentId { get; set; }

        public Student? Student { get; set; }

        [Required]
        public int CourseId { get; set; }

        public Course? Course { get; set; }

        public DateTime AppliedAt { get; set; } = DateTime.UtcNow;

        [StringLength(30)]
        public string Status { get; set; } = "Pending";

        [StringLength(1000)]
        public string? Remarks { get; set; }

        [StringLength(100)]
        public string? AcademicQualification { get; set; }

        [StringLength(100)]
        public string? PreviousSchool { get; set; }

        [StringLength(100)]
        public string? BoardName { get; set; }

        public decimal? Percentage { get; set; }

        public ICollection<ApplicationDocument> Documents { get; set; }
            = new List<ApplicationDocument>();
    }
}
