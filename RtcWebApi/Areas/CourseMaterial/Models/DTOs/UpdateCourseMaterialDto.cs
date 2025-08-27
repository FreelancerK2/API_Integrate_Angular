using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.CourseMaterial.Models.DTOs
{
    public class UpdateCourseMaterialDto
    {
        [Required]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        public int CourseId { get; set; }

        [StringLength(100)]
        public string ModuleId { get; set; }

        public bool IsActive { get; set; }

        public bool IsPublic { get; set; }
    }
}
