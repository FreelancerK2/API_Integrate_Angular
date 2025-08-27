using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.TeacherActivity.Models;
using System.ComponentModel.DataAnnotations;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.TeacherActivity.Controllers
{
    [Area("Instructor")]
    [ApiController]
    [Route("api/instructor/[controller]")]
    // [Authorize] // Temporarily disabled for testing
    public class ExaminationsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public ExaminationsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/instructor/examinations?instructorId={instructorId}&courseId={courseId}
        [HttpGet]
        public async Task<ActionResult<object>> GetExaminations(
            [FromQuery] int? instructorId = null,
            [FromQuery] int? courseId = null)
        {
            var query = _context.Examinations
                .Include(e => e.Course)
                .Include(e => e.Results)
                .AsQueryable();

            if (instructorId.HasValue)
                query = query.Where(e => e.Course.InstructorId == instructorId.Value);

            if (courseId.HasValue)
                query = query.Where(e => e.CourseId == courseId.Value);

            var examinations = await query
                .Select(e => new
                {
                    e.Id,
                    e.Title,
                    e.Description,
                    Course = new
                    {
                        e.Course.Id,
                        e.Course.Name,
                        e.Course.Description
                    },
                    e.ExamDate,
                    e.Duration,
                    e.IsActive,
                    e.CreatedAt,
                    e.UpdatedAt,
                    StudentCount = e.Results.Count,
                    CompletedCount = e.Results.Count(r => r.SubmittedAt.HasValue)
                })
                .ToListAsync();

            return Ok(examinations);
        }

        // GET: api/instructor/examinations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetExamination(int id, [FromQuery] int? instructorId = null)
        {
            var query = _context.Examinations
                .Include(e => e.Course)
                .Include(e => e.Results)
                .ThenInclude(r => r.Student)
                .AsQueryable();

            if (instructorId.HasValue)
                query = query.Where(e => e.Course.InstructorId == instructorId.Value);

            var examination = await query.FirstOrDefaultAsync(e => e.Id == id);

            if (examination == null)
                return NotFound("Examination not found");

            var examinationDetails = new
            {
                examination.Id,
                examination.Title,
                examination.Description,
                Course = new
                {
                    examination.Course.Id,
                    examination.Course.Name,
                    examination.Course.Description
                },
                examination.ExamDate,
                examination.Duration,
                examination.IsActive,
                examination.CreatedAt,
                examination.UpdatedAt,
                Results = examination.Results.Select(r => new
                {
                    r.Id,
                    StudentName = $"{r.Student.Name}",
                    IdCard = r.Student.IdCard,
                    r.MarksObtained,
                    r.IsPassed,
                    r.SubmittedAt,
                    r.Remarks
                })
            };

            return Ok(examinationDetails);
        }

        // POST: api/instructor/examinations
        [HttpPost]
        public async Task<ActionResult<object>> CreateExamination([FromBody] CreateExaminationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var course = await _context.Courses
                .FirstOrDefaultAsync(c => c.Id == request.CourseId && c.InstructorId == request.InstructorId);

            if (course == null)
                return NotFound("Course not found");

            var examination = new Examination
            {
                Title = request.Title,
                Description = request.Description,
                CourseId = request.CourseId,
                ExamDate = request.ExamDate,
                Duration = request.Duration,
                CreatedAt = DateTime.Now,
                IsActive = true
            };

            _context.Examinations.Add(examination);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetExamination), new { id = examination.Id, instructorId = request.InstructorId }, new
            {
                examination.Id,
                examination.Title,
                examination.ExamDate,
                // TotalMarks removed
                examination.CreatedAt,
                Message = "Examination created successfully"
            });
        }

        // PUT: api/instructor/examinations/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<object>> UpdateExamination(int id, [FromBody] UpdateExaminationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var examination = await _context.Examinations
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id && e.Course.InstructorId == request.InstructorId && e.IsActive);

            if (examination == null)
                return NotFound("Examination not found");

            examination.Title = request.Title;
            examination.Description = request.Description;
            examination.ExamDate = request.ExamDate;
            examination.Duration = request.Duration;
            // TotalMarks and PassingMarks removed
            examination.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                examination.Id,
                examination.Title,
                examination.ExamDate,
                examination.UpdatedAt,
                Message = "Examination updated successfully"
            });
        }

        // DELETE: api/instructor/examinations/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> DeleteExamination(int id, [FromQuery] int instructorId)
        {
            var examination = await _context.Examinations
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id && e.Course.InstructorId == instructorId && e.IsActive);

            if (examination == null)
                return NotFound("Examination not found");

            // Hard delete - remove from database
            _context.Examinations.Remove(examination);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Examination deleted successfully" });
        }

        // GET: api/instructor/examinations/{id}/results
        [HttpGet("{id}/results")]
        public async Task<ActionResult<object>> GetExaminationResults(int id, [FromQuery] int instructorId)
        {
            var examination = await _context.Examinations
                .Include(e => e.Results)
                .ThenInclude(r => r.Student)
                .FirstOrDefaultAsync(e => e.Id == id && e.Course.InstructorId == instructorId && e.IsActive);

            if (examination == null)
                return NotFound("Examination not found");

            var results = examination.Results.Select(r => new
            {
                r.Id,
                StudentName = $"{r.Student.Name}",
                StudentId = r.Student.IdCard,
                r.MarksObtained,
                r.IsPassed,
                r.SubmittedAt,
                r.Remarks,
                Percentage = (double)r.MarksObtained / 100 * 100 // Default total marks
            });

            return Ok(results);
        }

        // POST: api/instructor/examinations/{id}/grade
        [HttpPost("{id}/grade")]
        public async Task<ActionResult<object>> GradeExamination(int id, [FromBody] GradeExaminationRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var examination = await _context.Examinations
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id && e.Course.InstructorId == request.InstructorId && e.IsActive);

            if (examination == null)
                return NotFound("Examination not found");

            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.Id == request.StudentId);

            if (student == null)
                return NotFound("Student not found");

            var existingResult = await _context.ExaminationResults
                .FirstOrDefaultAsync(r => r.ExaminationId == id && r.StudentId == request.StudentId);

            if (existingResult != null)
            {
                existingResult.MarksObtained = request.MarksObtained;
                existingResult.IsPassed = request.MarksObtained >= 50; // Default passing mark
                existingResult.Remarks = request.Remarks;
                existingResult.UpdatedAt = DateTime.Now;
            }
            else
            {
                var result = new ExaminationResult
                {
                    StudentId = request.StudentId,
                    ExaminationId = id,
                    MarksObtained = request.MarksObtained,
                    IsPassed = request.MarksObtained >= 50, // Default passing mark
                    Remarks = request.Remarks,
                    SubmittedAt = DateTime.Now
                };
                _context.ExaminationResults.Add(result);
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                IdCard = request.StudentId,
                MarksObtained = request.MarksObtained,
                IsPassed = request.MarksObtained >= 50, // Default passing mark
                Message = "Examination graded successfully"
            });
        }
    }

    public class CreateExaminationRequest
    {
        public int InstructorId { get; set; }
        public int CourseId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [StringLength(500)]
        public string Description { get; set; } = "";

        public DateTime ExamDate { get; set; }
        public TimeSpan Duration { get; set; }
        // TotalMarks and PassingMarks removed - not in database schema
    }

    public class UpdateExaminationRequest
    {
        public int InstructorId { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = "";

        [StringLength(500)]
        public string Description { get; set; } = "";

        public DateTime ExamDate { get; set; }
        public TimeSpan Duration { get; set; }
        // TotalMarks and PassingMarks removed - not in database schema
    }

    public class GradeExaminationRequest
    {
        public int InstructorId { get; set; }
        public int StudentId { get; set; }
        public int MarksObtained { get; set; }
        public string? Remarks { get; set; }
    }
}