using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.SchoolAdministrator.Models;
namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext // Fixed the circular dependency by inheriting directly from DbContext
    {
        public DbSet<Activity> Activities { get; set; } = null!;
        public DbSet<LearningPath> LearningPaths { get; set; } = null!;
        public DbSet<Invitation> Invitations { get; set; } = null!;
        public DbSet<Progress> Progresses { get; set; } = null!;
        public DbSet<ReportRequest> ReportRequests { get; set; } = null!;
    }
}
