using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RtcWebApi.Areas.CourseMaterial.Models.DTOs;

namespace RtcWebApi.Areas.CourseMaterial.Services
{
    public interface ICourseMaterialService
    {
        Task<IEnumerable<CourseMaterialDto>> GetAllCourseMaterialsAsync();
        Task<CourseMaterialDto> GetCourseMaterialByIdAsync(Guid id);
        Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsByCourseAsync(int courseId);
        Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsByModuleAsync(string moduleId);
        Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsByFormatAsync(string fileFormat);
        Task<CourseMaterialDto> CreateCourseMaterialAsync(CreateCourseMaterialDto createDto);
        Task<bool> UpdateCourseMaterialAsync(Guid id, UpdateCourseMaterialDto updateDto);
        Task<bool> DeleteCourseMaterialAsync(Guid id);
        Task<bool> IncrementDownloadCountAsync(Guid id);
        Task<bool> IncrementViewCountAsync(Guid id);
        Task<string> GetFileUrlAsync(Guid id);
        Task<string> GetThumbnailUrlAsync(Guid id);
    }
}
