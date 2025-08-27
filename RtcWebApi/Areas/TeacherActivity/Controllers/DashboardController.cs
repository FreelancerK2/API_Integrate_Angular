using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;
using RtcWebApi.Areas.TeacherActivity.Models;

namespace RtcWebApi.Areas.TeacherActivity.Controllers
{
    [Area("Instructor")]
    [ApiController]
    [Route("api/instructor/[controller]")]
    // [Authorize] // Temporarily disabled for testing
    public class DashboardController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public DashboardController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/instructor/dashboard
        [HttpGet]
        public async Task<ActionResult<object>> GetDashboard([FromQuery] int? instructorId = null)
        {
            var query = _context.Instructors.AsQueryable();

            if (instructorId.HasValue)
                query = query.Where(i => i.Id == instructorId.Value);

            var instructors = await query
                .Include(i => i.Courses)
                .ThenInclude(c => c.EnrolledStudents)
                .Include(i => i.Announcements)
                .ToListAsync();

            // Get all students
            var students = await _context.Students
                .Include(s => s.Department)
                .OrderByDescending(s => s.Id)
                .Take(5)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Email,
                    Department = new
                    {
                        s.Department.Id,
                        s.Department.Name
                    }
                })
                .ToListAsync();

            // Get all courses
            var courses = await _context.Courses
                .Include(c => c.Instructor)
                .OrderByDescending(c => c.Id)
                .Take(5)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Description,
                    c.IsActive,
                    Instructor = new
                    {
                        c.Instructor.Id,
                        c.Instructor.Name
                    }
                })
                .ToListAsync();

            // Get all announcements
            var announcements = await _context.Announcements
                .Include(a => a.Author)
                .OrderByDescending(a => a.CreatedAt)
                .Take(5)
                .Select(a => new
                {
                    a.Id,
                    a.Title,
                    a.Content,
                    a.IsActive,
                    a.CreatedAt,
                    Author = new
                    {
                        a.Author.Id,
                        a.Author.Name
                    }
                })
                .ToListAsync();

            // Get attendance count
            var attendanceCount = await _context.Attendances.CountAsync();

            var dashboard = new
            {
                students = new
                {
                    count = await _context.Students.CountAsync(),
                    data = students
                },
                courses = new
                {
                    count = await _context.Courses.CountAsync(),
                    data = courses
                },
                announcements = new
                {
                    count = await _context.Announcements.CountAsync(),
                    data = announcements
                },
                attendance = new
                {
                    count = attendanceCount,
                    data = new List<object>()
                }
            };

            return Ok(dashboard);
        }

        // GET: api/instructor/dashboard/{instructorId}/student-activities
        [HttpGet("{instructorId}/student-activities")]
        public async Task<ActionResult<object>> GetStudentActivities(int instructorId)
        {
            var activities = await _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Course)
                .Where(a => a.Course.InstructorId == instructorId)
                .OrderByDescending(a => a.Date)
                .Take(20)
                .Select(a => new
                {
                    StudentName = a.Student.Name,
                    CourseName = a.Course.Name,
                    a.Status,
                    a.Date,
                    a.Remarks
                })
                .ToListAsync();

            return Ok(activities);
        }

        // GET: api/instructor/dashboard/{instructorId}/quick-links
        [HttpGet("{instructorId}/quick-links")]
        public ActionResult<object> GetQuickLinks(int instructorId)
        {
            var quickLinks = new
            {
                Courses = $"/api/instructor/courses?instructorId={instructorId}",
                Students = $"/api/instructor/students?instructorId={instructorId}",
                Attendance = $"/api/instructor/attendance?instructorId={instructorId}",
                Examinations = $"/api/instructor/examinations?instructorId={instructorId}",
                Announcements = $"/api/instructor/announcements?instructorId={instructorId}"
            };

            return Ok(quickLinks);
        }
    }
}