using RtcWebApi.Areas.SchoolAdministrator.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public class LearningPathDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string? Description { get; set; }

        public ICollection<LearningPathItemDto>? Items { get; set; }
    }

    public class LearningPathItemDto
    {
        public int Id { get; set; }
        public LearningPathItemType ItemType { get; set; }

        public int? ActivityId { get; set; }
        public string? ActivityName { get; set; } // optional if you want to show activity details

        public int? CompetencyId { get; set; }
        public string? LectureVideoUrl { get; set; }

        public int Order { get; set; }
        public bool IsRequired { get; set; }
    }
}
