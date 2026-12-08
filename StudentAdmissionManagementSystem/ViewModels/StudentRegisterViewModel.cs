
using System.ComponentModel.DataAnnotations;

namespace StudentAdmissionManagementSystem.ViewModels
{
    public class StudentRegisterViewModel
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(Student|Admin)$", ErrorMessage = "Select a valid account role.")]
        public string Role { get; set; } = "Student";

        [Required]
        [MinLength(8)]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password))]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
