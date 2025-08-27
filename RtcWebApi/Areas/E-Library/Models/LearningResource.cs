using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.ELibrary.Models
{
    public enum ResourceType
    {
        Book,
        PDF,
        Video,
        Article,
        Other
    }

    public class LearningResource
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        // ... other properties are the same ...
        public string? Author { get; set; }
        public string? Publisher { get; set; }
        public DateTime? PublishedDate { get; set; }
        public string? ISBN { get; set; }

        [Required]
        [Display(Name = "Resource Type")]
        public ResourceType ResourceType { get; set; }

        public string? Description { get; set; }
        public string? CoverImageUrl { get; set; }
        public string? AssetUrl { get; set; }
        public int ViewCount { get; set; } = 0;

        // --- UPDATED: The CategoryId is now required ---
        [Required(ErrorMessage = "Please select a category.")]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}