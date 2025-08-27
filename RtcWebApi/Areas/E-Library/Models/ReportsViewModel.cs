namespace RtcWebApi.Areas.ELibrary.Models
{
    public class ReportsViewModel
    {
        public List<LearningResource> MostViewedResources { get; set; } = new List<LearningResource>();
        public List<CategoryActivityReport> MostActiveCategories { get; set; } = new List<CategoryActivityReport>();
        public List<LearningResource> RecentUploads { get; set; } = new List<LearningResource>();

        // --- NEW PROPERTY ---
        public List<AuthorReport> AuthorReport { get; set; } = new List<AuthorReport>();
    }

    public class CategoryActivityReport
    {
        public string CategoryName { get; set; } = string.Empty;
        public int TotalViews { get; set; }
    }

    // --- NEW HELPER CLASS ---
    public class AuthorReport
    {
        public string AuthorName { get; set; } = string.Empty;
        public int ResourceCount { get; set; }
    }
}