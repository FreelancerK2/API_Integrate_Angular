namespace RtcWebApi.Areas.StudentActivitiesArea.Models
{
    public class CourseActivity
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = "";
        public string Type { get; set; } = "Assignment"; // Assignment, Quiz, Discussion
        public DateTime DueDate { get; set; }
        public string Description { get; set; } = "";
    }
}
