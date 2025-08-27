namespace RtcWebApi.Areas.Discussion.Models
{
    public class Comment
    {
        public int Id { get; set; }
        public int DiscussionThreadId { get; set; }
        public virtual DiscussionThread DiscussionThread { get; set; } = null!;
        public string Content { get; set; } = null!;
        public string CreatedBy { get; set; } = null!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsHidden { get; set; } = false;
    }
}
