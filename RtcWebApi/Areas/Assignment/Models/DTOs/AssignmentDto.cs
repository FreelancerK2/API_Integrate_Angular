using System;

namespace RtcWebApi.Areas.Assignment.Models.DTOs
{
    public class AssignmentDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public string Instructions { get; set; }
        public int SubmissionCount { get; set; }
    }
}