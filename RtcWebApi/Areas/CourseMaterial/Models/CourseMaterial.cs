using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.CourseMaterial.Models
{
    public class CourseMaterial
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string FileFormat { get; set; } // PDF, PPT, Word, Images, Audio, Video

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; }

        [StringLength(100)]
        public string FileName { get; set; }

        public long FileSize { get; set; } // File size in bytes

        [Required]
        public DateTime UploadDate { get; set; } = DateTime.UtcNow;

        [Required]
        public DateTime LastModified { get; set; } = DateTime.UtcNow;

        [StringLength(100)]
        public string UploadedBy { get; set; }

        public int CourseId { get; set; }

        public string ModuleId { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsPublic { get; set; } = false;

        [StringLength(500)]
        public string ThumbnailPath { get; set; } // For video/image previews

        public int DownloadCount { get; set; } = 0;

        public int ViewCount { get; set; } = 0;

        // Navigation properties
        public virtual Course Course { get; set; }
        public virtual Module Module { get; set; }
    }
}
