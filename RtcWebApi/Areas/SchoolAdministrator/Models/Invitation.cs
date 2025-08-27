using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.SchoolAdministrator.Models
{
    // -----------------------------
    // Invitation (to course as student/instructor)
    // -----------------------------
    public class Invitation
    {
        public int InvitationId { get; set; } // Unique identifier for the invitation
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!; // e.g., "Instructor" or "Student"
        public Course Course { get; set; } = null!;
        public string Token { get; set; } = null!; // one-time accept token
        public DateTime SentAt { get; set; } = DateTime.UtcNow;
        public bool Accepted { get; set; } = false;
        public DateTime? AcceptedAt { get; set; }
    }
}
