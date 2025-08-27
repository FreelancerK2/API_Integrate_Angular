using RtcWebApi.Areas.Auth.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RtcWebApi.Areas.AttendanceTracking.Models
{
    [Table("track_attendances")]
    public class Attendance
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; }

        public virtual User User { get; set; }

        [Required]
        public DateTime CheckInTime { get; set; }

        [ForeignKey("Session")]
        public Guid SessionId { get; set; }

        public virtual Session Session { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; }
    }
}