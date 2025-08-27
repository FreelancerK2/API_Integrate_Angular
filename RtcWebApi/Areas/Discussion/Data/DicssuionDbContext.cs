using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Discussion.Models;
namespace RtcWebApi.Data;
public partial class RtcWebApiDbContext // if using Identity
{
    public DbSet<DiscussionThread> DiscussionThreads { get; set; }
    public DbSet<Comment> Comments { get; set; }

    // protected override void OnModelCreating(ModelBuilder builder)
    // {
    //     base.OnModelCreating(builder);
    //     builder.Entity<DiscussionThread>()
    //            .HasMany(t => t.Comments)
    //            .WithOne(c => c.DiscussionThread)
    //            .HasForeignKey(c => c.DiscussionThreadId)
    //            .OnDelete(DeleteBehavior.Cascade);
    // }
}
