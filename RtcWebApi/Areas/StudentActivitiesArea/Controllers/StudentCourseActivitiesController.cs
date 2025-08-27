using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.StudentActivitiesArea.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.StudentActivitiesArea.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentCourseActivitiesController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public StudentCourseActivitiesController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/StudentCourseActivities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseActivity>>> GetCourseActivities()
        {
            return await _context.CourseActivities.ToListAsync();
        }

        // GET: api/StudentCourseActivities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseActivity>> GetCourseActivity(int id)
        {
            var courseActivity = await _context.CourseActivities.FindAsync(id);

            if (courseActivity == null)
            {
                return NotFound();
            }

            return courseActivity;
        }

        // PUT: api/StudentCourseActivities/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourseActivity(int id, CourseActivity courseActivity)
        {
            if (id != courseActivity.Id)
            {
                return BadRequest();
            }

            _context.Entry(courseActivity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseActivityExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/StudentCourseActivities
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CourseActivity>> PostCourseActivity(Data.CourseActivityDto courseActivityDto)
        {
            var courseActivity = courseActivityDto.ToCourseActivity();
            _context.CourseActivities.Add(courseActivity);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCourseActivity", new { id = courseActivity.Id }, courseActivity);
        }

        // DELETE: api/StudentCourseActivities/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourseActivity(int id)
        {
            var courseActivity = await _context.CourseActivities.FindAsync(id);
            if (courseActivity == null)
            {
                return NotFound();
            }

            _context.CourseActivities.Remove(courseActivity);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CourseActivityExists(int id)
        {
            return _context.CourseActivities.Any(e => e.Id == id);
        }
    }
}
