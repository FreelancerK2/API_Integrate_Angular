using RtcWebApi.Areas.SchoolAdministrator.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public class ReportRequestDto
    {
        public int ReportRequestId { get; set; }
        public string RequestedById { get; set; } = null!;
        public ReportType Type { get; set; }
        public int? CourseId { get; set; } // Use CourseId instead of full Course entity
        public string? CourseName { get; set; } // Optional: include course name for display
        public DateTime RequestedAt { get; set; }
        public string Status { get; set; } = "Pending";
        public string? OutputPath { get; set; }
    }
}
