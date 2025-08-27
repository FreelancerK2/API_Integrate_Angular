using System;
using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.Assignment.Models.DTOs
{
    public class AssignmentCreateDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required]
        public string Instructions { get; set; }
    }
}