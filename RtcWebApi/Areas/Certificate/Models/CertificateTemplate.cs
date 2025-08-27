using RtcWebApi.Areas.Certificate.Enums;

namespace RtcWebApi.Areas.Certificate.Models
{
    public class CertificateTemplate
    {
        public int Id { get; set; }
        public string TemplateName { get; set; } = "";
        public PaperSizeType PaperSize { get; set; }
        public string ImagePath { get; set; } = "";
    }
}
