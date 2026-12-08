
using System.ComponentModel.DataAnnotations;

namespace StudentAdmissionManagementSystem.Models
{
    public class ApplicationDocument
    {
        public int Id { get; set; }

        [Required]
        public int AdmissionApplicationId { get; set; }

        public AdmissionApplication? AdmissionApplication { get; set; }

        [Required]
        [StringLength(50)]
        public string DocumentType { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ContentType { get; set; }

        public long FileSize { get; set; }

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
