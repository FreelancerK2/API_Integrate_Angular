using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace RtcWebApi.Areas.AssignmentModels
{
    public class Submission
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        public Guid AssignmentId { get; set; }

        [JsonIgnore]
        public Assignment Assignment { get; set; }

        [Required]
        public string StudentId { get; set; }

        [Required]
        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;

        public string TextSubmission { get; set; }

        public string FilePath { get; set; }

        [StringLength(50)]
        public string FileName { get; set; }

        public string Comments { get; set; }
    }
}