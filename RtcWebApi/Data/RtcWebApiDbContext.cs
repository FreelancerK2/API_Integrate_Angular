using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using RtcWebApi.Areas.Auth.Models;
using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Areas.CourseMaterial.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext : IdentityDbContext<User, Role, int>
    {
        public RtcWebApiDbContext(DbContextOptions<RtcWebApiDbContext> options) : base(options)
        {
        }

        // CourseMaterial DbSets
        public DbSet<CourseMaterial> CourseMaterials { get; set; } = null!;
        public DbSet<Module> Modules { get; set; } = null!;

        // Authentication DbSets
        public DbSet<UserLoginHistory> UserLoginHistories { get; set; } = null!;
        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure UserLoginHistory relationship
            modelBuilder.Entity<UserLoginHistory>()
                .HasOne(uli => uli.User)
                .WithMany(u => u.LoginHistory)
                .HasForeignKey(uli => uli.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure RefreshToken relationship
            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Use default Identity table names to avoid conflicts
            // modelBuilder.Entity<User>().ToTable("AspNetUsers");
            // modelBuilder.Entity<Role>().ToTable("AspNetRoles");
            // modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserClaim<string>>().ToTable("AspNetUserClaims");
            // modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserLogin<string>>().ToTable("AspNetUserLogins");
            // modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserToken<string>>().ToTable("AspNetUserTokens");
            // modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityRoleClaim<string>>().ToTable("AspNetRoleClaims");
            // modelBuilder.Entity<Microsoft.AspNetCore.Identity.IdentityUserRole<string>>().ToTable("AspNetUserRoles");

            modelBuilder.Entity<RtcWebApi.Areas.AssignmentModels.Submission>()
                .HasOne(s => s.Assignment)
                .WithMany(a => a.Submissions)
                .HasForeignKey(s => s.AssignmentId);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .HasPrincipalKey(s => s.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Attendance>()
                .HasOne(a => a.Course)
                .WithMany(c => c.Attendances)
                .HasForeignKey(a => a.CourseId)
                .HasPrincipalKey(c => c.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.ExaminationResult>()
                .HasOne(e => e.Student)
                .WithMany(s => s.ExaminationResults)
                .HasForeignKey(e => e.StudentId)
                .HasPrincipalKey(s => s.Id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.ExaminationResult>()
                .HasOne(e => e.Examination)
                .WithMany(ex => ex.Results)
                .HasForeignKey(e => e.ExaminationId)
                .HasPrincipalKey(ex => ex.Id)
                .OnDelete(DeleteBehavior.Restrict);

            // Configure many-to-many relationship between Course and Student
            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Course>()
                .HasMany(c => c.EnrolledStudents)
                .WithMany(s => s.EnrolledCourses)
                .UsingEntity(j => j.ToTable("CourseStudent"));

            // Configure other TeacherActivity relationships
            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Instructor>()
                .HasOne(i => i.Department)
                .WithMany(d => d.Instructors)
                .HasForeignKey(i => i.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Student>()
                .HasOne(s => s.Department)
                .WithMany(d => d.Students)
                .HasForeignKey(s => s.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Course>()
                .HasOne(c => c.Instructor)
                .WithMany(i => i.Courses)
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Examination>()
                .HasOne(e => e.Course)
                .WithMany(c => c.Examinations)
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Announcement>()
                .HasOne(a => a.Author)
                .WithMany(i => i.Announcements)
                .HasForeignKey(a => a.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<RtcWebApi.Areas.TeacherActivity.Models.Announcement>()
                .HasOne(a => a.Department)
                .WithMany(d => d.Announcements)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            // CourseMaterial relationships
            modelBuilder.Entity<CourseMaterial>()
                .HasOne(cm => cm.Course)
                .WithMany()
                .HasForeignKey(cm => cm.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CourseMaterial>()
                .HasOne(cm => cm.Module)
                .WithMany(m => m.CourseMaterials)
                .HasForeignKey(cm => cm.ModuleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Module>()
                .HasOne(m => m.Course)
                .WithMany()
                .HasForeignKey(m => m.CourseId)
                .OnDelete(DeleteBehavior.Restrict);
        }
        // Department management is now handled by TeacherActivity module
    }
}
