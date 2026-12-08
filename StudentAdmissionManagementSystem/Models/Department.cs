
using System.ComponentModel.DataAnnotations;

namespace StudentAdmissionManagementSystem.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        public ICollection<Course> Courses { get; set; }
            = new List<Course>();
    }
}
