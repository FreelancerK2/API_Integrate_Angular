namespace RtcWebApi.Areas.StudentActivitiesArea.Data
{
    public class CourseActivityDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = "";
        public string Type { get; set; } = "Assignment"; // Assignment, Quiz, Discussion
        public DateTime DueDate { get; set; }
        public string Description { get; set; } = "";

        public Models.CourseActivity ToCourseActivity()
        {
            return new Models.CourseActivity
            {
                CourseId = this.CourseId,
                Title = this.Title,
                Type = this.Type,
                DueDate = this.DueDate,
                Description = this.Description
            };
        } 
    }
}
