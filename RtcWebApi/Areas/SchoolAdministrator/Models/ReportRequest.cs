using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RtcWebApi.Areas.TeacherActivity.Models;


namespace RtcWebApi.Areas.SchoolAdministrator.Models
{

    // -----------------------------
    // Report Request (progress/report generation)
    // -----------------------------
    public enum ReportType
    {
        CourseProgress,
        ClassActivity
    }
    public class ReportRequest
    {
        public int ReportRequestId { get; set; }
        public string RequestedById { get; set; } = null!;

        public ReportType Type { get; set; }
        public Course? Course { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public string Status { get; set; } = "Pending"; // Pending, Ready, Failed etc.
        public string? OutputPath { get; set; } // location of generated file (PDF/CSV)
    }
}
