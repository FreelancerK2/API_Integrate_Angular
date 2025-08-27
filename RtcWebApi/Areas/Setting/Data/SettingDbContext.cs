using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Setting.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext
    {
        public DbSet<SchoolSetting> SchoolSettings { get; set; } = null!;
        public DbSet<Terms> Terms { get; set; } = null!;
        public DbSet<ContactInfo> ContactInfos { get; set; } = null!;
    }

}
