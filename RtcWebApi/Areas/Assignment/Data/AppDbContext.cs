using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.AssignmentModels;
using RtcWebApi.Areas.StudentActivitiesArea.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext
    {

        public DbSet<Assignment> Assignments { get; set; } = null!;
        public DbSet<Submission> Submissions { get; set; } = null!;
        public DbSet<RtcWebApi.Areas.StudentActivitiesArea.Models.Annoucement> Annoucement { get; set; } = default!;
    }
}