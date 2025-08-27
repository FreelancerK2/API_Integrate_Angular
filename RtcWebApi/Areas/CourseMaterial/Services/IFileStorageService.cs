using Microsoft.AspNetCore.Http;

namespace RtcWebApi.Areas.CourseMaterial.Services
{
    public interface IFileStorageService
    {
        Task<string> SaveFileAsync(IFormFile file, string folder);
        Task<bool> DeleteFileAsync(string filePath);
        Task<string> GenerateThumbnailAsync(string filePath, string fileFormat);
        bool IsValidFileFormat(IFormFile file);
        long GetMaxFileSize();
        string[] GetAllowedFileFormats();
    }
}
