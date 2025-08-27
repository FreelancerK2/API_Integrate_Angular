using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.CourseMaterial.Models.DTOs
{
    public class CreateCourseMaterialDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [StringLength(50)]
        public string FileFormat { get; set; }

        public int CourseId { get; set; }

        [StringLength(100)]
        public string ModuleId { get; set; }

        [StringLength(100)]
        public string UploadedBy { get; set; }

        public bool IsPublic { get; set; } = false;
    }
}
