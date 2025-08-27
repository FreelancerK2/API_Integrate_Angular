using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.TeacherActivity.Models;
using System.ComponentModel.DataAnnotations;

namespace RtcWebApi.Areas.TeacherActivity.Controllers
{
    [Area("Instructor")]
    [ApiController]
    [Route("api/instructor/[controller]")]
    // [Authorize] // Temporarily disabled for testing
    public class CoursesController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public CoursesController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/instructor/courses?instructorId={instructorId}
        [HttpGet]
        public async Task<ActionResult<object>> GetCourses([FromQuery] int? instructorId = null)
        {
            var query = _context.Courses
                .Include(c => c.EnrolledStudents)
                .Include(c => c.Examinations)
                .Include(c => c.Instructor)
                .Where(c => c.IsActive);

            // Filter by instructor if specified
            if (instructorId.HasValue)
            {
                query = query.Where(c => c.InstructorId == instructorId.Value);
            }

            var courses = await query
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.CreatedAt,
                    c.UpdatedAt,
                    Instructor = new
                    {
                        c.Instructor.Id,
                        c.Instructor.Name,
                        c.Instructor.Email
                    },
                    StudentCount = c.EnrolledStudents.Count,
                    ExaminationCount = c.Examinations.Count(),
                    c.IsActive
                })
                .ToListAsync();

            return Ok(courses);
        }

        // GET: api/instructor/courses/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetCourse(int id, [FromQuery] int instructorId)
        {
            var course = await _context.Courses
                .Include(c => c.EnrolledStudents)
                .Include(c => c.Examinations)
                .Include(c => c.Instructor)
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == instructorId && c.IsActive);

            if (course == null)
                return NotFound("Course not found");

            var courseDetails = new
            {
                course.Id,
                course.Name,
                course.Description,
                course.CreatedAt,
                course.UpdatedAt,
                course.IsActive,
                Instructor = new
                {
                    course.Instructor.Id,
                    course.Instructor.Name,
                    course.Instructor.Email
                },
                Students = course.EnrolledStudents.Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Email,
                    s.IdCard
                }),
                Examinations = new List<object>() // Temporarily disabled
            };

            return Ok(courseDetails);
        }

        // POST: api/instructor/courses
        [HttpPost]
        public async Task<ActionResult<object>> CreateCourse([FromBody] CreateCourseRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.Id == request.InstructorId);

            if (instructor == null)
                return NotFound("Instructor not found");

            // Check if course name already exists
            var existingCourse = await _context.Courses
                .FirstOrDefaultAsync(c => c.Name == request.Name);

            if (existingCourse != null)
                return BadRequest("Course code already exists");

            var course = new Course
            {
                Name = request.Name,
                Description = request.Description,
                InstructorId = request.InstructorId,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCourse), new { id = course.Id, instructorId = course.InstructorId }, new
            {
                course.Id,
                course.Name,
                course.CreatedAt,
                Message = "Course created successfully"
            });
        }

        // PUT: api/instructor/courses/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<object>> UpdateCourse(int id, [FromBody] UpdateCourseRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == request.InstructorId && c.IsActive);

            if (course == null)
                return NotFound("Course not found");

            // Check if course name already exists for different course
            if (request.Name != course.Name)
            {
                var existingCourse = await _context.Courses
                    .FirstOrDefaultAsync(c => c.Name == request.Name && c.Id != id);

                if (existingCourse != null)
                    return BadRequest("Course code already exists");
            }

            course.Name = request.Name;
            course.Description = request.Description;
            course.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                course.Id,
                course.Name,
                course.UpdatedAt,
                Message = "Course updated successfully"
            });
        }

        // DELETE: api/instructor/courses/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> DeleteCourse(int id, [FromQuery] int instructorId)
        {
            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == instructorId && c.IsActive);

            if (course == null)
                return NotFound("Course not found");

            // Hard delete - remove from database
            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Course deleted successfully" });
        }

        // GET: api/instructor/courses/{id}/enrolled-students
        [HttpGet("{id}/enrolled-students")]
        public async Task<ActionResult<object>> GetEnrolledStudents(int id, [FromQuery] int instructorId)
        {
            var course = await _context.Courses
                .Include(c => c.EnrolledStudents)
                .ThenInclude(s => s.Department)
                .FirstOrDefaultAsync(c => c.Id == id && c.InstructorId == instructorId && c.IsActive);

            if (course == null)
                return NotFound("Course not found");

            var students = course.EnrolledStudents.Select(s => new
            {
                s.Id,
                s.Name,
                s.Email,
                s.IdCard,
                Department = s.Department?.Name,
                EnrollmentDate = s.CreatedAt
            });

            return Ok(students);
        }
    }

    public class CreateCourseRequest
    {
        public int InstructorId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [StringLength(500)]
        public string Description { get; set; } = "";
    }

    public class UpdateCourseRequest
    {
        public int InstructorId { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [StringLength(500)]
        public string Description { get; set; } = "";
    }
}