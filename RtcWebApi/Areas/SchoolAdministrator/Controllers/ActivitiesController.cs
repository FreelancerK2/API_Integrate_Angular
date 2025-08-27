using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.SchoolAdministrator.Data;
using RtcWebApi.Areas.SchoolAdministrator.Models;
using RtcWebApi.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RtcWebApi.Areas.SchoolAdministrator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ActivitiesController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public ActivitiesController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/Activities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityDto>>> GetActivities()
        {
            var activities = await _context.Activities
                .Include(a => a.Course) // Include Course
                .Select(a => new ActivityDto
                {
                    ActivityId = a.ActivityId,
                    Title = a.Title,
                    Description = a.Description,
                    DueDate = a.DueDate,
                    CourseId = a.Course.Id,
                    CourseName = a.Course.Name
                })
                .ToListAsync();

            return Ok(activities);
        }

        // GET: api/Activities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityDto>> GetActivity(int id)
        {
            var activity = await _context.Activities
                .Include(a => a.Course)
                .FirstOrDefaultAsync(a => a.ActivityId == id);

            if (activity == null)
                return NotFound();

            var dto = new ActivityDto
            {
                ActivityId = activity.ActivityId,
                Title = activity.Title,
                Description = activity.Description,
                DueDate = activity.DueDate,
                CourseId = activity.Course.Id,
                CourseName = activity.Course.Name
            };

            return Ok(dto);
        }

        // PUT: api/Activities/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutActivity(int id, ActivityDto dto)
        {
            if (id != dto.ActivityId)
                return BadRequest();

            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                return BadRequest($"Course with ID {dto.CourseId} not found.");

            var activity = await _context.Activities.FindAsync(id);
            if (activity == null)
                return NotFound();

            activity.Title = dto.Title;
            activity.Description = dto.Description;
            activity.DueDate = dto.DueDate;
            activity.Course = course;

            _context.Entry(activity).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // POST: api/Activities
        [HttpPost]
        public async Task<ActionResult<ActivityDto>> PostActivity(ActivityDto dto)
        {
            var course = await _context.Courses.FindAsync(dto.CourseId);
            if (course == null)
                return BadRequest($"Course with ID {dto.CourseId} not found.");

            var activity = new Activity
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Course = course
            };

            _context.Activities.Add(activity);
            await _context.SaveChangesAsync();

            dto.ActivityId = activity.ActivityId;
            dto.CourseName = course.Name;

            return CreatedAtAction(nameof(GetActivity), new { id = activity.ActivityId }, dto);
        }

        // DELETE: api/Activities/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteActivity(int id)
        {
            var activity = await _context.Activities.FindAsync(id);
            if (activity == null)
                return NotFound();

            _context.Activities.Remove(activity);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
