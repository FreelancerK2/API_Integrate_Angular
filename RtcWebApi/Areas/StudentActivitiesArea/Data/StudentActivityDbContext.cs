using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.StudentActivitiesArea.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext // Ensure the class inherits from DbContext
    {

        public DbSet<CourseActivity> CourseActivities { get; set; } = null!;
        public DbSet<StudentCourse> StudentCourses { get; set; } = null!;
    }
}