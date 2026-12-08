
using System.ComponentModel.DataAnnotations;

namespace StudentAdmissionManagementSystem.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Duration { get; set; } = string.Empty;

        [Range(1, 10000)]
        public int Seats { get; set; }

        [Range(0, 100000000)]
        public decimal Fees { get; set; }

        [Required]
        public int DepartmentId { get; set; }

        public Department? Department { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
