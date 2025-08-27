using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class Department
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";//Name in Khmer

        [StringLength(500)]
        public string Description { get; set; } = "";//Description in Khmer

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Instructor> Instructors { get; set; } = new List<Instructor>();
        public virtual ICollection<Student> Students { get; set; } = new List<Student>();
        public virtual ICollection<Announcement> Announcements { get; set; } = new List<Announcement>();
    }
}
