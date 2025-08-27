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
    public class AttendanceController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public AttendanceController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/instructor/attendance?instructorId={instructorId}&courseId={courseId}&date={date}
        [HttpGet]
        public async Task<ActionResult<object>> GetAttendance(
            [FromQuery] int? instructorId = null,
            [FromQuery] int? courseId = null,
            [FromQuery] DateTime? date = null)
        {
            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Course)
                .AsQueryable();

            // Filter by instructor if specified
            if (instructorId.HasValue)
                query = query.Where(a => a.Course.InstructorId == instructorId.Value);

            if (courseId.HasValue)
                query = query.Where(a => a.CourseId == courseId.Value);

            if (date.HasValue)
                query = query.Where(a => a.Date.Date == date.Value.Date);

            var attendance = await query
                .OrderBy(a => a.Course.Name)
                .ThenBy(a => a.Student.Name)
                .ThenBy(a => a.Date)
                .Select(a => new
                {
                    a.Id,
                    Student = new
                    {
                        a.Student.Id,
                        a.Student.Name,
                        a.Student.IdCard
                    },
                    Course = new
                    {
                        a.Course.Id,
                        a.Course.Name,
                        a.Course.Description
                    },
                    a.Date,
                    a.Status,
                    a.Remarks
                })
                .ToListAsync();

            return Ok(attendance);
        }

        // GET: api/instructor/attendance/report?instructorId={instructorId}&courseId={courseId}&startDate={startDate}&endDate={endDate}
        [HttpGet("report")]
        public async Task<ActionResult<object>> GetAttendanceReport(
            [FromQuery] int instructorId,
            [FromQuery] int? courseId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var query = _context.Attendances
                .Include(a => a.Student)
                .Include(a => a.Course)
                .Where(a => a.Course.InstructorId == instructorId);

            if (courseId.HasValue)
                query = query.Where(a => a.CourseId == courseId.Value);

            if (startDate.HasValue)
                query = query.Where(a => a.Date >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(a => a.Date <= endDate.Value);

            var report = await query
                .GroupBy(a => new { a.StudentId, StudentName = a.Student.Name, CourseName = a.Course.Name })
                .Select(g => new
                {
                    StudentName = g.Key.StudentName,
                    CourseName = g.Key.CourseName,
                    TotalSessions = g.Count(),
                    PresentCount = g.Count(a => a.Status == AttendanceStatus.Present),
                    AbsentCount = g.Count(a => a.Status == AttendanceStatus.Absent),
                    LateCount = g.Count(a => a.Status == AttendanceStatus.Late),
                    ExcusedCount = g.Count(a => a.Status == AttendanceStatus.Excused),
                    AttendanceRate = (double)g.Count(a => a.Status == AttendanceStatus.Present) / g.Count() * 100
                })
                .ToListAsync();

            return Ok(report);
        }

        // POST: api/instructor/attendance/mark
        [HttpPost("mark")]
        public async Task<ActionResult<object>> MarkAttendance([FromBody] MarkAttendanceRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.InstructorId == request.InstructorId);

            if (course == null)
                return NotFound("Course not found");

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.StudentId);

            if (student == null)
                return NotFound("Student not found");

            Attendance? existingAttendance = await _context.Attendances
                .FirstOrDefaultAsync(a => a.CourseId == request.CourseId &&
                                        a.StudentId == request.StudentId &&
                                        a.Date.Date == request.Date.Date);

            if (existingAttendance != null)
            {
                existingAttendance.Status = request.Status;
                existingAttendance.Remarks = request.Remarks;
                existingAttendance.UpdatedAt = DateTime.Now;
            }
            else
            {
                var attendance = new Attendance
                {
                    StudentId = request.StudentId,
                    CourseId = request.CourseId,
                    Date = request.Date,
                    Status = request.Status,
                    Remarks = request.Remarks
                };
                _context.Attendances.Add(attendance);
            }

            await _context.SaveChangesAsync();

            return Ok(new { Message = "Attendance marked successfully" });
        }

        // POST: api/instructor/attendance/bulk-mark
        [HttpPost("bulk-mark")]
        public async Task<ActionResult<object>> BulkMarkAttendance([FromBody] BulkMarkAttendanceRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.InstructorId == request.InstructorId);

            if (course == null)
                return NotFound("Course not found");

            var results = new List<object>();

            foreach (var attendance in request.Attendances)
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Id == attendance.StudentId);

                if (student == null)
                {
                    results.Add(new
                    {
                        IdCard = attendance.StudentId,
                        Status = "Student not found"
                    });
                    continue;
                }

                var existingAttendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.CourseId == request.CourseId &&
                                            a.StudentId == attendance.StudentId &&
                                            a.Date.Date == request.Date.Date);

                if (existingAttendance != null)
                {
                    existingAttendance.Status = attendance.Status;
                    existingAttendance.Remarks = attendance.Remarks;
                    existingAttendance.UpdatedAt = DateTime.Now;
                }
                else
                {
                    var newAttendance = new Attendance
                    {
                        StudentId = attendance.StudentId,
                        CourseId = request.CourseId,
                        Date = request.Date,
                        Status = attendance.Status,
                        Remarks = attendance.Remarks
                    };
                    _context.Attendances.Add(newAttendance);
                }

                results.Add(new
                {
                    IdCard = attendance.StudentId,
                    StudentName = $"{student.Name}",
                    Status = "Marked"
                });
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                CourseId = request.CourseId,
                Date = request.Date,
                Results = results
            });
        }
    }

    public class MarkAttendanceRequest
    {
        public int InstructorId { get; set; }
        public int CourseId { get; set; }
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
    }

    public class BulkMarkAttendanceRequest
    {
        public int InstructorId { get; set; }
        public int CourseId { get; set; }
        public DateTime Date { get; set; }
        public List<StudentAttendance> Attendances { get; set; } = new();
    }

    public class StudentAttendance
    {
        public int StudentId { get; set; }
        public AttendanceStatus Status { get; set; }
        public string? Remarks { get; set; }
    }
}