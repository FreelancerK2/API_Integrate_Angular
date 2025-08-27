namespace RtcWebApi.Areas.ELibrary.Models
{
    public class DashboardViewModel
    {
        public int TotalResources { get; set; }
        public int TotalCategories { get; set; }
        public int TotalBooks { get; set; }
        public int TotalPdfs { get; set; }
        public int TotalVideos { get; set; }

        // This will hold the 5 most recently added resources
        public List<LearningResource> RecentlyAddedResources { get; set; } = new List<LearningResource>();
    }
}