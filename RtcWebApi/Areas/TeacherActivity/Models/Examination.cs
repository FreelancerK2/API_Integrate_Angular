using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class Examination
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [StringLength(500)]
        public string? Description { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; } = null!;

        public DateTime ExamDate { get; set; }
        public TimeSpan Duration { get; set; }

        // TotalMarks and PassingMarks removed - not in database schema

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<ExaminationResult> Results { get; set; } = new List<ExaminationResult>();
    }
}