using System;

namespace RtcWebApi.Areas.CourseMaterial.Models.DTOs
{
    public class CourseMaterialDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string FileFormat { get; set; }
        public string FileName { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadDate { get; set; }
        public DateTime LastModified { get; set; }
        public string UploadedBy { get; set; }
        public int CourseId { get; set; }
        public string ModuleId { get; set; }
        public bool IsActive { get; set; }
        public bool IsPublic { get; set; }
        public string ThumbnailPath { get; set; }
        public int DownloadCount { get; set; }
        public int ViewCount { get; set; }
        public string CourseName { get; set; }
        public string ModuleName { get; set; }
        public string FileUrl { get; set; }
        public string ThumbnailUrl { get; set; }
    }
}
