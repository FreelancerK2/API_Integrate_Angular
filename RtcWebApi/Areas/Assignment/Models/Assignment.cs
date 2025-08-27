using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.AssignmentModels
{
    public class Assignment
    {
        [Key]
        public Guid Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        [Required]
        public string Instructions { get; set; }

        public ICollection<Submission> Submissions { get; set; } = new List<Submission>();
    }
}