namespace RtcWebApi.Areas.StudentActivitiesArea.Data
{
    public class StudentCourseDto
    {
        public string StudentId { get; set; } = "";
        public int CourseId { get; set; }
        public DateTime EnrollDate { get; set; }
        public DateTime? LastVisited { get; set; }

        public Models.StudentCourse ToStudentCourse()
        {
            return new Models.StudentCourse
            {
                StudentId = this.StudentId,
                CourseId = this.CourseId,
                EnrollDate = this.EnrollDate,
                LastVisited = this.LastVisited
            };
        }
    }
}
