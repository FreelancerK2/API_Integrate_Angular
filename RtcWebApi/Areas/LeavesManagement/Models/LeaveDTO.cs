namespace RtcWebApi.Areas.LeavesManagement.Models
{
    public class LeaveDTO
    {
        public string User { get; set; } = null!;
        public DateTime RequestDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = "";
        public string ApprovedBy { get; set; } = ""; // User who approved the leave, if applicable
        public string Status { get; set; } = "Pending"; // e.g., Pending, Approved, Rejected

        public IFormFile? Attachment { get; set; }
    }
}
