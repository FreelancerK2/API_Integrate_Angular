using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.LeavesManagement.Models;
namespace RtcWebApi.Data;

public partial class RtcWebApiDbContext
{

    public DbSet<TrainingCv> TrainingCvs { get; set; }
    public DbSet<Leave> Leaves { get; set; }
}
