namespace RtcWebApi.Areas.ELibrary.Models
{
    // This class defines the data shape for our public API.
    public class LearningResourceDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Author { get; set; }
        public string? Description { get; set; }
        public string ResourceType { get; set; } = string.Empty; // Send the type as a simple string
        public string? CategoryName { get; set; } // Send the category name, not the ID
        public string? CoverImageUrl { get; set; }
        public string? AssetUrl { get; set; }
        public int ViewCount { get; set; }
    }
}