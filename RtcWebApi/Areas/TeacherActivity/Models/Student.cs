using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = "";

        [StringLength(20)]
        public string IdCard { get; set; } = "";

        public int DepartmentId { get; set; }
        public virtual Department Department { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation properties
        public virtual ICollection<Course> EnrolledCourses { get; set; } = new List<Course>();
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<ExaminationResult> ExaminationResults { get; set; } = new List<ExaminationResult>();
    }
}