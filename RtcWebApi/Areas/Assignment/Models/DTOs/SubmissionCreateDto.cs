using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.Assignment.Models.DTOs
{
    public class SubmissionCreateDto
    {
        [Required]
        public string StudentId { get; set; }

        public string TextSubmission { get; set; }

        public string Comments { get; set; }
        public IFormFile File { get; set; }
    }
}