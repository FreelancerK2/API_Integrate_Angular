using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        public int InstructorId { get; set; }
        public virtual Instructor Instructor { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual ICollection<Student> EnrolledStudents { get; set; } = new List<Student>();
        public virtual ICollection<Examination> Examinations { get; set; } = new List<Examination>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    }
}