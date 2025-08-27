using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.LeavesManagement.Models
{
    public class trainingcvDTO
    {
        [Required]
        public string UserId { get; set; } = null!;

        public string Qualifications { get; set; } = "";
        public string Experience { get; set; } = "";
        public string ContactDetails { get; set; } = "";
    }
}
