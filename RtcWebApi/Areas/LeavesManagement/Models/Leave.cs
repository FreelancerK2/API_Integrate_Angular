namespace RtcWebApi.Areas.LeavesManagement.Models
{
    public class Leave
    {
        public int Id { get; set; }
        public string User { get; set; } = null!;
        public DateTime RequestDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = "";
        public string ApprovedBy { get; set; } = ""; // User who approved the leave, if applicable
        public string Status { get; set; } = "Pending"; // e.g., Pending, Approved, Rejected

        public string Attachment { get; set; } = "";
        // Additional properties can be added as needed
    }
}
