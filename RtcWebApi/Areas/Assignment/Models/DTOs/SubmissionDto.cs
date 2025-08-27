using System;

namespace RtcWebApi.Areas.Assignment.Models.DTOs
{
    public class SubmissionDto
    {
        public Guid Id { get; set; }
        public Guid AssignmentId { get; set; }
        public string StudentId { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string TextSubmission { get; set; }
        public string Comments { get; set; }
        public IFormFile File{ get; set; }
    }
}