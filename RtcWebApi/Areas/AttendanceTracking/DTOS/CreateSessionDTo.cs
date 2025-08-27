using System;
using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.AttendanceTracking.Models.DTOs
{
    public class CreateSessionDto
    {
        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string Description { get; set; }
    }
}