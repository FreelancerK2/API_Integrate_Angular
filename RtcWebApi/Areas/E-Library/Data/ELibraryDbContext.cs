using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.ELibrary.Models;

namespace RtcWebApi.Data
{
    public partial class RtcWebApiDbContext
    {

        // Change this line from "Books" to "LearningResources"
        public DbSet<LearningResource> LearningResources { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Tag> Tags { get; set; }
    }
}