using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.CourseMaterial.Models
{
    public class Module
    {
        [Key]
        public string Id { get; set; } = Guid.NewGuid().ToString();

        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public int Order { get; set; }

        public int CourseId { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Course Course { get; set; }
        public virtual ICollection<CourseMaterial> CourseMaterials { get; set; } = new List<CourseMaterial>();
    }
}
