namespace RtcWebApi.Areas.Certificate.Services
{
    public class UpdateCertificateDto
    {
        public string StudentName { get; set; } = "";
        public string CourseName { get; set; } = "";
        public DateTime CompletedDate { get; set; }
        public string StudentEmail { get; set; } = "";
        public int TemplateId { get; set; }
    }
}
