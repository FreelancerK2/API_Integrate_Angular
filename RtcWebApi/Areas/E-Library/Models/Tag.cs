using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.ELibrary.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        // Navigation property for the many-to-many relationship
        public ICollection<LearningResource> LearningResources { get; set; } = new List<LearningResource>();
    }
}