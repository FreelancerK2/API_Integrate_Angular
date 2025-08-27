using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Areas.SchoolAdministrator.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public class ActivityDto
    {
        public int ActivityId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }

        // Instead of sending the full Course entity, send only what’s necessary
        public int CourseId { get; set; }
        public string? CourseName { get; set; }

    }
}
