namespace RtcWebApi.Areas.Discussion.Models
{
    public class DiscussionThread
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Body { get; set; }
        public string CreatedBy { get; set; } = null!; // username or user id
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsClosed { get; set; } = false;

        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
