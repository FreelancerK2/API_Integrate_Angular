namespace RtcWebApi.Areas.Discussion.Models.Dtos
{
    public class CreateThreadDto
    {
        public string Title { get; set; } = null!;
        public string? Body { get; set; }
    }

    public class CreateCommentDto
    {
        public string Content { get; set; } = null!;
    }

    public class ModerateThreadDto
    {
        public bool Close { get; set; }
    }

    public class ModerateCommentDto
    {
        public bool Hide { get; set; }
    }
}
