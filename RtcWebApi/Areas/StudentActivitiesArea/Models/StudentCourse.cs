namespace RtcWebApi.Areas.StudentActivitiesArea.Models
{
    public class StudentCourse
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = "";
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public DateTime? LastVisited { get; set; }
    }

}
