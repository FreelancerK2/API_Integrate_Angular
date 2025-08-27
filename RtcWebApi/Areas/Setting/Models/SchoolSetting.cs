namespace RtcWebApi.Areas.Setting.Models
{
    public class SchoolSetting
    {
        public int Id { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public string LogoUrl { get; set; } = string.Empty;
        public string ContactEmail { get; set; } = string.Empty;
        public string ContactPhone { get; set; } = string.Empty;
        public string TimeZone { get; set; } = string.Empty;
    }
}
