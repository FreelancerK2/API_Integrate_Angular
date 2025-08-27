namespace RtcWebApi.Areas.Certificate.Models
{
    public class Certificate
    {
        public int Id { get; set; }
        public string StudentName { get; set; } = "";
        public string CourseName { get; set; } = "";
        public DateTime CompletedDate { get; set; }
        public string FilePath { get; set; } = "";
        public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;
        public int TemplateId { get; set; }
    }

}
