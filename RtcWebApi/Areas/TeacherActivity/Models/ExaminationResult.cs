using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Models
{
    public class ExaminationResult
    {
        public int Id { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; } = null!;

        public int ExaminationId { get; set; }
        public virtual Examination Examination { get; set; } = null!;

        public int MarksObtained { get; set; }
        public bool IsPassed { get; set; }

        public DateTime? SubmittedAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        [StringLength(500)]
        public string? Remarks { get; set; }
    }
}