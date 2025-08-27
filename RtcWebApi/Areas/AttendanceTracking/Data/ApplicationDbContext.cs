using RtcWebApi.Areas.AttendanceTracking.Models;
using Microsoft.EntityFrameworkCore;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext
    {
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Attendance> TrackAttendances { get; set; }
    }
}