
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace StudentAdmissionManagementSystem.Services
{
    public class FileUploadService
    {
        private readonly IWebHostEnvironment _environment;

        private readonly string[] _allowedExtensions =
        {
            ".pdf", ".jpg", ".jpeg", ".png"
        };

        public FileUploadService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> UploadFileAsync(
            IFormFile file,
            string folderName = "documents")
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("Please select a file.");

            if (file.Length > 5 * 1024 * 1024)
                throw new InvalidOperationException(
                    "File size must not exceed 5 MB.");

            string extension =
                Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!_allowedExtensions.Contains(extension))
                throw new InvalidOperationException(
                    "Only PDF, JPG, JPEG and PNG files are allowed.");

            if (string.IsNullOrWhiteSpace(folderName) ||
                folderName.Any(c => !char.IsLetterOrDigit(c) &&
                                    c != '-' && c != '_'))
                throw new ArgumentException("Invalid folder name.");

            string webRoot = _environment.WebRootPath
                ?? Path.Combine(_environment.ContentRootPath, "wwwroot");

            string uploadFolder = Path.Combine(
                webRoot, "uploads", folderName);

            Directory.CreateDirectory(uploadFolder);

            string uniqueFileName =
                $"{Guid.NewGuid()}{extension}";

            string filePath = Path.Combine(
                uploadFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/uploads/{folderName}/{uniqueFileName}";
        }
    }
}
