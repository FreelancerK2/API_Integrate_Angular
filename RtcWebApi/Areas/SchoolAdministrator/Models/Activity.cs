using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RtcWebApi.Areas.TeacherActivity.Models;
 

namespace RtcWebApi.Areas.SchoolAdministrator.Models
{
    public class Activity
    {
        public int ActivityId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public virtual Course Course { get; set; } = null!;
    }
}
