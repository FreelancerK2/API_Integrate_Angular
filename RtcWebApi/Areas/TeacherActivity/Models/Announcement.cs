using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class Announcement
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = "";

        public int AuthorId { get; set; }
        public virtual Instructor Author { get; set; } = null!;

        public int? DepartmentId { get; set; }
        public virtual Department? Department { get; set; }

        // Type and Priority removed - not in database schema

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public enum AnnouncementType
    {
        General,
        Course,
        Examination,
        Attendance,
        Emergency
    }

    public enum AnnouncementPriority
    {
        Low,
        Normal,
        High,
        Urgent
    }
}