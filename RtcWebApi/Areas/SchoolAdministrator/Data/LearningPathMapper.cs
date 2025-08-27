using RtcWebApi.Areas.SchoolAdministrator.Models;
using System.Collections.Generic;
using System.Linq;

namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public class LearningPathMapper
    {
        // Map LearningPath to LearningPathDto
        public static LearningPathDto ToDto(LearningPath path)
        {
            if (path == null) return null!;

            return new LearningPathDto
            {
                Id = path.Id,
                Name = path.Name,
                Description = path.Description,
                Items = path.Items?.Select(ToDto).ToList()
            };
        }

        // Map LearningPathItem to LearningPathItemDto
        public static LearningPathItemDto ToDto(LearningPathItem item)
        {
            if (item == null) return null!;

            return new LearningPathItemDto
            {
                Id = item.Id,
                ItemType = item.ItemType,
                ActivityId = item.Activity?.ActivityId,
                CompetencyId = item.CompetencyId,
                LectureVideoUrl = item.LectureVideoUrl,
                Order = item.Order,
                IsRequired = item.IsRequired
            };
        }

        // Optionally: map a list of LearningPaths
        public static List<LearningPathDto> ToDto(List<LearningPath> paths)
        {
            return paths.Select(ToDto).ToList();
        }
    }
}
