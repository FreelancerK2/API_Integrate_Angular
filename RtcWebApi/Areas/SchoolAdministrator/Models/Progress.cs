using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RtcWebApi.Areas.SchoolAdministrator.Models
{
    // -----------------------------
    // Progress (per user per activity)
    // -----------------------------
    public class Progress
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;
 
        public int ActivityId { get; set; }
        public Activity Activity { get; set; } = null!;

        public bool Completed { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
