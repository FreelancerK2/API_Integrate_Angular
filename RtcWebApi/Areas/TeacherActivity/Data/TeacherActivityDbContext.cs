using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext
    {
        public DbSet<Department> Departments { get; set; } = null!;
        public DbSet<Instructor> Instructors { get; set; } = null!;
        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Examination> Examinations { get; set; } = null!;
        public DbSet<ExaminationResult> ExaminationResults { get; set; } = null!;
        public DbSet<Attendance> Attendances { get; set; } = null!;
        public DbSet<Announcement> Announcements { get; set; } = null!;
    }
}
