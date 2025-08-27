using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.TeacherActivity.Controllers
{
    [Area("Instructor")]
    [ApiController]
    [Route("api/instructor/[controller]")]
    // [Authorize] // Temporarily disabled for testing
    public class StudentsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public StudentsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/instructor/students?instructorId={instructorId}
        [HttpGet]
        public async Task<ActionResult<object>> GetStudents([FromQuery] int? instructorId = null)
        {
            var query = _context.Students
                .Include(s => s.Department)
                .AsQueryable();

            if (instructorId.HasValue)
            {
                query = query.Where(s => s.EnrolledCourses.Any(c => c.InstructorId == instructorId.Value));
            }

            var students = await query
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.Email,
                    s.IdCard,
                    Department = new
                    {
                        s.Department.Id,
                        s.Department.Name
                    },
                    s.DepartmentId
                })
                .ToListAsync();

            return Ok(students);
        }

        // GET: api/instructor/students/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetStudent(int id)
        {
            var student = await _context.Students
                .Include(s => s.Department)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound("Student not found");

            var studentData = new
            {
                student.Id,
                student.Name,
                student.Email,
                student.IdCard,
                Department = new
                {
                    student.Department.Id,
                    student.Department.Name
                },
                student.DepartmentId
            };

            return Ok(studentData);
        }

        // POST: api/instructor/students
        [HttpPost]
        public async Task<ActionResult<object>> CreateStudent([FromBody] CreateStudentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId);

            if (department == null)
                return NotFound("Department not found");

            var student = new Student
            {
                Name = request.Name,
                Email = request.Email,
                IdCard = request.IdCard,
                DepartmentId = request.DepartmentId
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, new
            {
                student.Id,
                student.Name,
                student.Email,
                student.IdCard,
                Department = new
                {
                    department.Id,
                    department.Name
                },
                Message = "Student created successfully"
            });
        }

        // PUT: api/instructor/students/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<object>> UpdateStudent(int id, [FromBody] UpdateStudentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound("Student not found");

            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId);

            if (department == null)
                return NotFound("Department not found");

            student.Name = request.Name;
            student.Email = request.Email;
            student.IdCard = request.IdCard;
            student.DepartmentId = request.DepartmentId;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                student.Id,
                student.Name,
                student.Email,
                student.IdCard,
                Department = new
                {
                    department.Id,
                    department.Name
                },
                Message = "Student updated successfully"
            });
        }

        // DELETE: api/instructor/students/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> DeleteStudent(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student == null)
                return NotFound("Student not found");

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Student deleted successfully" });
        }

        // POST: api/instructor/students/invite
        [HttpPost("invite")]
        public async Task<ActionResult<object>> InviteStudents([FromBody] InviteStudentsRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.InstructorId == request.InstructorId);

            if (course == null)
                return NotFound("Course not found");

            var results = new List<object>();

            foreach (var email in request.StudentEmails)
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(s => s.Email == email);

                if (student == null)
                {
                    // Create new student if doesn't exist
                    student = new Student
                    {
                        Name = "New Student",
                        Email = email,
                        IdCard = $"STU{DateTime.Now:yyyyMMddHHmmss}",
                        DepartmentId = course.Instructor.DepartmentId
                    };
                    _context.Students.Add(student);
                }

                // Check if already enrolled
                var isEnrolled = await _context.Courses
                    .AnyAsync(c => c.Id == request.CourseId && c.EnrolledStudents.Any(s => s.Id == student.Id));

                if (!isEnrolled)
                {
                    course.EnrolledStudents.Add(student);
                    results.Add(new
                    {
                        Email = email,
                        Status = "Invited",
                        StudentId = student.Id
                    });
                }
                else
                {
                    results.Add(new
                    {
                        Email = email,
                        Status = "Already Enrolled",
                        StudentId = student.Id
                    });
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                CourseId = request.CourseId,
                CourseName = course.Name,
                InvitationResults = results
            });
        }

        // POST: api/instructor/students/invite-by-code
        [HttpPost("invite-by-code")]
        public async Task<ActionResult<object>> InviteByCode([FromBody] InviteByCodeRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Name == request.CourseCode && c.InstructorId == request.InstructorId);

            if (course == null)
                return NotFound("Course not found or invalid course code");

            return Ok(new
            {
                CourseId = course.Id,
                CourseTitle = course.Name,
                CourseName = course.Name,
                EnrollmentUrl = $"/api/instructor/students/enroll?courseCode={course.Name}"
            });
        }

        // POST: api/instructor/students/enroll
        [HttpPost("enroll")]
        public async Task<ActionResult<object>> EnrollStudent([FromBody] EnrollStudentRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Name == request.CourseCode);

            if (course == null)
                return NotFound("Course not found");

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Email == request.StudentEmail);

            if (student == null)
                return NotFound("Student not found");

            var isEnrolled = await _context.Courses
                .AnyAsync(c => c.Id == course.Id && c.EnrolledStudents.Any(s => s.Id == student.Id));

            if (isEnrolled)
                return BadRequest("Student is already enrolled in this course");

            course.EnrolledStudents.Add(student);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                Message = "Student enrolled successfully",
                CourseId = course.Id,
                StudentId = student.Id
            });
        }
    }

    public class InviteStudentsRequest
    {
        public int InstructorId { get; set; }
        public int CourseId { get; set; }
        public List<string> StudentEmails { get; set; } = new();
    }

    public class InviteByCodeRequest
    {
        public int InstructorId { get; set; }
        public string CourseCode { get; set; } = "";
    }

    public class EnrollStudentRequest
    {
        public string CourseCode { get; set; } = "";
        public string StudentEmail { get; set; } = "";
    }

    public class CreateStudentRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string IdCard { get; set; } = "";
        public int DepartmentId { get; set; }
    }

    public class UpdateStudentRequest
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string IdCard { get; set; } = "";
        public int DepartmentId { get; set; }
    }
}