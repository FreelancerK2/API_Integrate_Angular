using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.ELibrary.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        // Navigation property: A Category can have many LearningResources
        public ICollection<LearningResource> LearningResources { get; set; } = new List<LearningResource>();
    }
}