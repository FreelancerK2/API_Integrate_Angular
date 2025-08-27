using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using System.ComponentModel.DataAnnotations;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.TeacherActivity.Controllers
{
    [Area("Instructor")]
    [ApiController]
    [Route("api/instructor/[controller]")]
    // [Authorize] // Temporarily disabled for testing
    public class AnnouncementsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public AnnouncementsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/instructor/announcements?instructorId={instructorId}&courseId={courseId}
        [HttpGet]
        public async Task<ActionResult<object>> GetAnnouncements(
            [FromQuery] int? instructorId = null,
            [FromQuery] int? courseId = null)
        {
            var query = _context.Announcements
                .Include(a => a.Department)
                .Include(a => a.Author)
                .Where(a => a.IsActive);

            // Filter by instructor if specified
            if (instructorId.HasValue)
                query = query.Where(a => a.AuthorId == instructorId.Value);

            if (courseId.HasValue)
                query = query.Where(a => a.DepartmentId == courseId.Value);

            // Type filtering removed - not in database schema

            var announcements = await query
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Content,
                    Author = new
                    {
                        a.Author.Id,
                        a.Author.Name,
                        a.Author.Email
                    },
                    DepartmentName = a.Department != null ? a.Department.Name : null,
                    a.CreatedAt,
                    IsRecent = a.CreatedAt >= DateTime.Now.AddDays(-1)
                })
                .ToListAsync();

            return Ok(announcements);
        }

        // GET: api/instructor/announcements/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetAnnouncement(int id, [FromQuery] int instructorId)
        {
            var announcement = await _context.Announcements
                .Include(a => a.Department)
                .Include(a => a.Author)
                .FirstOrDefaultAsync(a => a.Id == id && a.AuthorId == instructorId && a.IsActive);

            if (announcement == null)
                return NotFound("Announcement not found");

            var announcementDetails = new
            {
                announcement.Id,
                announcement.Title,
                announcement.Content,
                Author = new
                {
                    announcement.Author.Id,
                    announcement.Author.Name,
                    announcement.Author.Email
                },
                DepartmentName = announcement.Department?.Name,
                announcement.CreatedAt,
                announcement.UpdatedAt
            };

            return Ok(announcementDetails);
        }

        // POST: api/instructor/announcements
        [HttpPost]
        public async Task<ActionResult<object>> CreateAnnouncement([FromBody] CreateAnnouncementRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId);

            if (instructor == null)
                return NotFound("Instructor not found");

            if (request.CourseId.HasValue)
            {
                var course = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Id == request.CourseId.Value && c.InstructorId == request.InstructorId);

                if (course == null)
                    return NotFound("Course not found");
            }

            var announcement = new Announcement
            {
                Title = request.Title,
                Content = request.Content,
                AuthorId = request.InstructorId,
                DepartmentId = request.CourseId, // Using CourseId as DepartmentId
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Announcements.Add(announcement);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAnnouncement), new { id = announcement.Id, instructorId = request.InstructorId }, new
            {
                announcement.Id,
                announcement.Title,
                announcement.CreatedAt,
                Message = "Announcement created successfully"
            });
        }

        // PUT: api/instructor/announcements/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<object>> UpdateAnnouncement(int id, [FromBody] UpdateAnnouncementRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.Id == id && a.AuthorId == request.InstructorId && a.IsActive);

            if (announcement == null)
                return NotFound("Announcement not found");

            if (request.CourseId.HasValue)
            {
                var course = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Id == request.CourseId.Value && c.InstructorId == request.InstructorId);

                if (course == null)
                    return NotFound("Course not found");
            }

            announcement.Title = request.Title;
            announcement.Content = request.Content;
            announcement.DepartmentId = request.CourseId; // Using CourseId as DepartmentId
            announcement.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                announcement.Id,
                announcement.Title,
                announcement.UpdatedAt,
                Message = "Announcement updated successfully"
            });
        }

        // DELETE: api/instructor/announcements/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> DeleteAnnouncement(int id, [FromQuery] int instructorId)
        {
            var announcement = await _context.Announcements
                .FirstOrDefaultAsync(a => a.Id == id && a.AuthorId == instructorId && a.IsActive);

            if (announcement == null)
                return NotFound("Announcement not found");

            // Hard delete - remove from database
            _context.Announcements.Remove(announcement);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Announcement deleted successfully" });
        }

        // GET: api/instructor/announcements/notifications?instructorId={instructorId}
        [HttpGet("notifications")]
        public async Task<ActionResult<object>> GetNotifications([FromQuery] int instructorId)
        {
            var notifications = await _context.Announcements
                .Include(a => a.Department)
                .Where(a => a.AuthorId == instructorId &&
                           a.IsActive &&
                           a.CreatedAt >= DateTime.Now.AddDays(-7))
                .OrderByDescending(a => a.CreatedAt)
                .Take(10)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Content,
                    DepartmentName = a.Department != null ? a.Department.Name : null,
                    a.CreatedAt,
                    IsRecent = a.CreatedAt >= DateTime.Now.AddDays(-1)
                })
                .ToListAsync();

            return Ok(notifications);
        }
    }

    public class CreateAnnouncementRequest
    {
        public int InstructorId { get; set; }
        public int? CourseId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = "";

        // Type and Priority removed - not in database schema
    }

    public class UpdateAnnouncementRequest
    {
        public int InstructorId { get; set; }
        public int? CourseId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [Required]
        [StringLength(1000)]
        public string Content { get; set; } = "";

        // Type and Priority removed - not in database schema
    }
}