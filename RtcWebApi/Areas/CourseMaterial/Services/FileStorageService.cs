using Microsoft.AspNetCore.Http;

namespace RtcWebApi.Areas.CourseMaterial.Services
{
    public class FileStorageService : IFileStorageService
    {
        private readonly string _uploadsPath;
        private readonly string[] _allowedFormats = { "PDF", "PPT", "PPTX", "DOC", "DOCX", "JPG", "JPEG", "PNG", "GIF", "MP3", "MP4", "AVI", "MOV" };
        private readonly long _maxFileSize = 100 * 1024 * 1024; // 100 MB

        public FileStorageService()
        {
            _uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "coursematerials");
            Directory.CreateDirectory(_uploadsPath);
        }

        public async Task<string> SaveFileAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File is empty or null");

            if (!IsValidFileFormat(file))
                throw new ArgumentException("File format not supported");

            if (file.Length > _maxFileSize)
                throw new ArgumentException("File size exceeds maximum allowed size");

            var folderPath = Path.Combine(_uploadsPath, folder);
            Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return filePath;
        }

        public async Task<bool> DeleteFileAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return false;

            try
            {
                File.Delete(filePath);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<string> GenerateThumbnailAsync(string filePath, string fileFormat)
        {
            if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
                return null;

            var imageFormats = new[] { "JPG", "JPEG", "PNG", "GIF" };
            if (!imageFormats.Contains(fileFormat.ToUpper()))
                return null;

            try
            {
                var thumbnailPath = Path.Combine(_uploadsPath, "thumbnails");
                Directory.CreateDirectory(thumbnailPath);

                var thumbnailFileName = $"{Guid.NewGuid()}_thumb.jpg";
                var thumbnailFilePath = Path.Combine(thumbnailPath, thumbnailFileName);

                // For now, just return the original file path for images
                // In a real implementation, you would generate thumbnails here
                return filePath;
            }
            catch
            {
                return null;
            }
        }

        public bool IsValidFileFormat(IFormFile file)
        {
            if (file == null)
                return false;

            var extension = Path.GetExtension(file.FileName).ToUpper().TrimStart('.');
            return _allowedFormats.Contains(extension);
        }

        public long GetMaxFileSize()
        {
            return _maxFileSize;
        }

        public string[] GetAllowedFileFormats()
        {
            return _allowedFormats;
        }
    }
}
