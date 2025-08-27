namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public class InvitationDto
    {
        public int InvitationId { get; set; }
        public string Email { get; set; } = null!;
        public string Role { get; set; } = null!;
        public int CourseId { get; set; } // Use CourseId instead of full Course object
        public string Token { get; set; } = null!;
        public DateTime SentAt { get; set; }
        public bool Accepted { get; set; }
        public DateTime? AcceptedAt { get; set; }
    }
}
