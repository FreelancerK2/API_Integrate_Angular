using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Certificate.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext
    {
        public DbSet<Certificate> Certificates { get; set; }
        public DbSet<CertificateTemplate> CertificateTemplates { get; set; }
    }
}
