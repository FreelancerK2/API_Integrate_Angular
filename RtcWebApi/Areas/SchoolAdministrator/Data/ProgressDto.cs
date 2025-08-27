 namespace RtcWebApi.Areas.SchoolAdministrator.Data
{
    public class ProgressDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public int ActivityId { get; set; }
        public bool Completed { get; set; }
        public DateTime? CompletedAt { get; set; }

        // Optional: include basic activity info if needed
        public ActivityDto? Activity { get; set; }
    }
   
}
