using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Areas.SchoolAdministrator.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public static class ActivityMapper
    {
        public static ActivityDto ToDto(this Activity activity)
        {
            return new ActivityDto
            {
                ActivityId = activity.ActivityId,
                Title = activity.Title,
                Description = activity.Description,
                DueDate = activity.DueDate,
                CourseId = activity.Course.Id,  // `Id` is actually Course in your entity
                CourseName = activity.Course.Name
            };
        }

        public static Activity ToEntity(this ActivityDto dto, Course course)
        {
            return new Activity
            {
                ActivityId = dto.ActivityId,
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Course = course
            };
        }
    }

}
