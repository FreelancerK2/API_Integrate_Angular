using System.ComponentModel.DataAnnotations;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";

        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Course> Courses { get; set; } = new List<Course>();
        public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    }
}