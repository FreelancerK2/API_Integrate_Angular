using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.CourseMaterial.Models;
using RtcWebApi.Areas.CourseMaterial.Models.DTOs;
using RtcWebApi.Data;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.CourseMaterial.Services
{
    public class CourseMaterialService : ICourseMaterialService
    {
        private readonly RtcWebApiDbContext _context;

        public CourseMaterialService(RtcWebApiDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseMaterialDto>> GetAllCourseMaterialsAsync()
        {
            return await _context.CourseMaterials
                .Include(cm => cm.Course)
                .Include(cm => cm.Module)
                .Where(cm => cm.IsActive)
                .Select(cm => new CourseMaterialDto
                {
                    Id = cm.Id,
                    Title = cm.Title,
                    Description = cm.Description,
                    FileFormat = cm.FileFormat,
                    FileName = cm.FileName,
                    FileSize = cm.FileSize,
                    UploadDate = cm.UploadDate,
                    LastModified = cm.LastModified,
                    UploadedBy = cm.UploadedBy,
                    CourseId = cm.CourseId,
                    ModuleId = cm.ModuleId,
                    IsActive = cm.IsActive,
                    IsPublic = cm.IsPublic,
                    ThumbnailPath = cm.ThumbnailPath,
                    DownloadCount = cm.DownloadCount,
                    ViewCount = cm.ViewCount,
                    CourseName = cm.Course != null ? cm.Course.Name : null,
                    ModuleName = cm.Module != null ? cm.Module.Name : null,
                    FileUrl = $"/api/coursematerial/{cm.Id}/download",
                    ThumbnailUrl = !string.IsNullOrEmpty(cm.ThumbnailPath) ? $"/api/coursematerial/{cm.Id}/thumbnail" : null
                })
                .ToListAsync();
        }

        public async Task<CourseMaterialDto> GetCourseMaterialByIdAsync(Guid id)
        {
            var courseMaterial = await _context.CourseMaterials
                .Include(cm => cm.Course)
                .Include(cm => cm.Module)
                .FirstOrDefaultAsync(cm => cm.Id == id && cm.IsActive);

            if (courseMaterial == null)
                return null;

            return new CourseMaterialDto
            {
                Id = courseMaterial.Id,
                Title = courseMaterial.Title,
                Description = courseMaterial.Description,
                FileFormat = courseMaterial.FileFormat,
                FileName = courseMaterial.FileName,
                FileSize = courseMaterial.FileSize,
                UploadDate = courseMaterial.UploadDate,
                LastModified = courseMaterial.LastModified,
                UploadedBy = courseMaterial.UploadedBy,
                CourseId = courseMaterial.CourseId,
                ModuleId = courseMaterial.ModuleId,
                IsActive = courseMaterial.IsActive,
                IsPublic = courseMaterial.IsPublic,
                ThumbnailPath = courseMaterial.ThumbnailPath,
                DownloadCount = courseMaterial.DownloadCount,
                ViewCount = courseMaterial.ViewCount,
                CourseName = courseMaterial.Course != null ? courseMaterial.Course.Name : null,
                ModuleName = courseMaterial.Module != null ? courseMaterial.Module.Name : null,
                FileUrl = $"/api/coursematerial/{courseMaterial.Id}/download",
                ThumbnailUrl = !string.IsNullOrEmpty(courseMaterial.ThumbnailPath) ? $"/api/coursematerial/{courseMaterial.Id}/thumbnail" : null
            };
        }

        public async Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsByCourseAsync(int courseId)
        {
            return await _context.CourseMaterials
                .Include(cm => cm.Course)
                .Include(cm => cm.Module)
                .Where(cm => cm.CourseId == courseId && cm.IsActive)
                .Select(cm => new CourseMaterialDto
                {
                    Id = cm.Id,
                    Title = cm.Title,
                    Description = cm.Description,
                    FileFormat = cm.FileFormat,
                    FileName = cm.FileName,
                    FileSize = cm.FileSize,
                    UploadDate = cm.UploadDate,
                    LastModified = cm.LastModified,
                    UploadedBy = cm.UploadedBy,
                    CourseId = cm.CourseId,
                    ModuleId = cm.ModuleId,
                    IsActive = cm.IsActive,
                    IsPublic = cm.IsPublic,
                    ThumbnailPath = cm.ThumbnailPath,
                    DownloadCount = cm.DownloadCount,
                    ViewCount = cm.ViewCount,
                    CourseName = cm.Course != null ? cm.Course.Name : null,
                    ModuleName = cm.Module != null ? cm.Module.Name : null,
                    FileUrl = $"/api/coursematerial/{cm.Id}/download",
                    ThumbnailUrl = !string.IsNullOrEmpty(cm.ThumbnailPath) ? $"/api/coursematerial/{cm.Id}/thumbnail" : null
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsByModuleAsync(string moduleId)
        {
            return await _context.CourseMaterials
                .Include(cm => cm.Course)
                .Include(cm => cm.Module)
                .Where(cm => cm.ModuleId == moduleId && cm.IsActive)
                .Select(cm => new CourseMaterialDto
                {
                    Id = cm.Id,
                    Title = cm.Title,
                    Description = cm.Description,
                    FileFormat = cm.FileFormat,
                    FileName = cm.FileName,
                    FileSize = cm.FileSize,
                    UploadDate = cm.UploadDate,
                    LastModified = cm.LastModified,
                    UploadedBy = cm.UploadedBy,
                    CourseId = cm.CourseId,
                    ModuleId = cm.ModuleId,
                    IsActive = cm.IsActive,
                    IsPublic = cm.IsPublic,
                    ThumbnailPath = cm.ThumbnailPath,
                    DownloadCount = cm.DownloadCount,
                    ViewCount = cm.ViewCount,
                    CourseName = cm.Course != null ? cm.Course.Name : null,
                    ModuleName = cm.Module != null ? cm.Module.Name : null,
                    FileUrl = $"/api/coursematerial/{cm.Id}/download",
                    ThumbnailUrl = !string.IsNullOrEmpty(cm.ThumbnailPath) ? $"/api/coursematerial/{cm.Id}/thumbnail" : null
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<CourseMaterialDto>> GetCourseMaterialsByFormatAsync(string fileFormat)
        {
            return await _context.CourseMaterials
                .Include(cm => cm.Course)
                .Include(cm => cm.Module)
                .Where(cm => cm.FileFormat.ToLower() == fileFormat.ToLower() && cm.IsActive)
                .Select(cm => new CourseMaterialDto
                {
                    Id = cm.Id,
                    Title = cm.Title,
                    Description = cm.Description,
                    FileFormat = cm.FileFormat,
                    FileName = cm.FileName,
                    FileSize = cm.FileSize,
                    UploadDate = cm.UploadDate,
                    LastModified = cm.LastModified,
                    UploadedBy = cm.UploadedBy,
                    CourseId = cm.CourseId,
                    ModuleId = cm.ModuleId,
                    IsActive = cm.IsActive,
                    IsPublic = cm.IsPublic,
                    ThumbnailPath = cm.ThumbnailPath,
                    DownloadCount = cm.DownloadCount,
                    ViewCount = cm.ViewCount,
                    CourseName = cm.Course != null ? cm.Course.Name : null,
                    ModuleName = cm.Module != null ? cm.Module.Name : null,
                    FileUrl = $"/api/coursematerial/{cm.Id}/download",
                    ThumbnailUrl = !string.IsNullOrEmpty(cm.ThumbnailPath) ? $"/api/coursematerial/{cm.Id}/thumbnail" : null
                })
                .ToListAsync();
        }

        public async Task<CourseMaterialDto> CreateCourseMaterialAsync(CreateCourseMaterialDto createDto)
        {
            var courseMaterial = new RtcWebApi.Areas.CourseMaterial.Models.CourseMaterial
            {
                Id = Guid.NewGuid(),
                Title = createDto.Title,
                Description = createDto.Description,
                FileFormat = createDto.FileFormat,
                CourseId = createDto.CourseId,
                ModuleId = createDto.ModuleId,
                UploadedBy = createDto.UploadedBy,
                IsPublic = createDto.IsPublic,
                UploadDate = DateTime.UtcNow,
                LastModified = DateTime.UtcNow
            };

            _context.CourseMaterials.Add(courseMaterial);
            await _context.SaveChangesAsync();

            return await GetCourseMaterialByIdAsync(courseMaterial.Id);
        }

        public async Task<bool> UpdateCourseMaterialAsync(Guid id, UpdateCourseMaterialDto updateDto)
        {
            var courseMaterial = await _context.CourseMaterials.FindAsync(id);
            if (courseMaterial == null)
                return false;

            courseMaterial.Title = updateDto.Title;
            courseMaterial.Description = updateDto.Description;
            courseMaterial.CourseId = updateDto.CourseId;
            courseMaterial.ModuleId = updateDto.ModuleId;
            courseMaterial.IsActive = updateDto.IsActive;
            courseMaterial.IsPublic = updateDto.IsPublic;
            courseMaterial.LastModified = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCourseMaterialAsync(Guid id)
        {
            var courseMaterial = await _context.CourseMaterials.FindAsync(id);
            if (courseMaterial == null)
                return false;

            courseMaterial.IsActive = false;
            courseMaterial.LastModified = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IncrementDownloadCountAsync(Guid id)
        {
            var courseMaterial = await _context.CourseMaterials.FindAsync(id);
            if (courseMaterial == null)
                return false;

            courseMaterial.DownloadCount++;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IncrementViewCountAsync(Guid id)
        {
            var courseMaterial = await _context.CourseMaterials.FindAsync(id);
            if (courseMaterial == null)
                return false;

            courseMaterial.ViewCount++;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<string> GetFileUrlAsync(Guid id)
        {
            var courseMaterial = await _context.CourseMaterials.FindAsync(id);
            return courseMaterial?.FilePath;
        }

        public async Task<string> GetThumbnailUrlAsync(Guid id)
        {
            var courseMaterial = await _context.CourseMaterials.FindAsync(id);
            return courseMaterial?.ThumbnailPath;
        }
    }
}
