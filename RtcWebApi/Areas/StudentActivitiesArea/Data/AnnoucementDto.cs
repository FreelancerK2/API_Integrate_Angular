namespace RtcWebApi.Areas.StudentActivitiesArea.Data
{
    public class AnnoucementDto
    {
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public Models.Annoucement ToAnnoucement()
        {
            return new Models.Annoucement
            {
                Title = this.Title,
                Content = this.Content,
                CreatedAt = this.CreatedAt,
                IsActive = this.IsActive
            };
        }
    }
}
