using System;

namespace RtcWebApi.Areas.AttendanceTracking.Models.DTOs
{
    public class AttendanceDto
    {
        public Guid Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
        public DateTime CheckInTime { get; set; }
        public Guid SessionId { get; set; }
        public string SessionName { get; set; }
        public string Status { get; set; }
    }
}