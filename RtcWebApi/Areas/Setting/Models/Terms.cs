namespace RtcWebApi.Areas.Setting.Models
{
    public class Terms
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
