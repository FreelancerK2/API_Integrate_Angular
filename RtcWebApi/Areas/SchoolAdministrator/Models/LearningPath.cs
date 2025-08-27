using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RtcWebApi.Areas.SchoolAdministrator.Models
{
    public class LearningPath
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        // Make collection non-nullable and initialize
        public ICollection<LearningPathItem> Items { get; set; } = new List<LearningPathItem>();
    }
    public enum LearningPathItemType
    {
        Activity,
        LectureVideo
    }
    public class LearningPathItem
    {
        public int Id { get; set; }

        public int LearningPathId { get; set; }
        public LearningPath LearningPath { get; set; } = null!;

        public LearningPathItemType ItemType { get; set; }

        public Activity? Activity { get; set; }

        public int? CompetencyId { get; set; }

        public string? LectureVideoUrl { get; set; }

        public int Order { get; set; } // sequence position

        public bool IsRequired { get; set; } = true;
    }
    }
