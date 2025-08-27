using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Areas.Auth.Models;
using RtcWebApi.Data;
using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace RtcWebApi.Areas.TeacherActivity.Controllers
{
    [Area("Instructor")]
    [ApiController]
    [Route("api/instructor/[controller]")]
    // [Authorize] // Temporarily disabled for testing
    public class InstructorsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;
        private readonly UserManager<User> _userManager;

        public InstructorsController(RtcWebApiDbContext context, UserManager<User> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/instructor/instructors
        [HttpGet]
        public async Task<ActionResult<object>> GetInstructors()
        {
            var instructors = await _context.Instructors
                .Include(i => i.Department)
                .Select(i => new
                {
                    i.Id,
                    i.Name,
                    i.Email,
                    DepartmentName = i.Department != null ? i.Department.Name : null,
                    i.CreatedAt,
                    CourseCount = i.Courses.Count,
                    AnnouncementCount = i.Announcements.Count
                })
                .ToListAsync();

            return Ok(instructors);
        }

        // GET: api/instructor/instructors/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetInstructor(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Department)
                .Include(i => i.Courses)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound("Instructor not found");

            var instructorDetails = new
            {
                instructor.Id,
                instructor.Name,
                instructor.Email,
                DepartmentName = instructor.Department?.Name,
                instructor.CreatedAt,
                Courses = instructor.Courses.Select(c => new { c.Id, c.Name, c.Description }),
                CourseCount = instructor.Courses.Count,
                AnnouncementCount = instructor.Announcements.Count
            };

            return Ok(instructorDetails);
        }

        // POST: api/instructor/instructors
        [HttpPost]
        public async Task<ActionResult<object>> CreateInstructor([FromBody] CreateInstructorRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if email already exists
            var existingInstructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.Email == request.Email);

            if (existingInstructor != null)
                return BadRequest("Instructor with this email already exists");

            // Check if department exists
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId);

            if (department == null)
                return NotFound("Department not found");

            // Create instructor
            var instructor = new Instructor
            {
                Name = request.Name,
                Email = request.Email,
                DepartmentId = request.DepartmentId,
                CreatedAt = DateTime.Now
            };

            _context.Instructors.Add(instructor);
            _context.SaveChanges();
            // Create user account if requested
            if (request.CreateUserAccount)
            {
                var user = new User
                {
                    UserName = request.Email,
                    NormalizedUserName = request.Email.ToUpper(),
                    Email = request.Email,
                    NormalizedEmail = request.Email.ToUpper(),
                    PasswordHash = HashPassword(request.Password),
                    SecurityStamp = Guid.NewGuid().ToString(),
                    ConcurrencyStamp = Guid.NewGuid().ToString(),
                    EmailConfirmed = true,
                    PhoneNumber = request.PhoneNumber ?? "",
                    PhoneNumberConfirmed = false,
                    TwoFactorEnabled = false,
                    AccessFailedCount = 0
                };

                _context.Users.Add(user);
                _context.SaveChanges();
                // Assign instructor role
                var instructorRole = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Name == "Instructor" || r.Name == "Faculty");

                if (instructorRole == null)
                {
                    // Create instructor role if it doesn't exist
                    instructorRole = new Role
                    {
                        Name = "Instructor",
                        NormalizedName = "INSTRUCTOR",
                        ConcurrencyStamp = Guid.NewGuid().ToString()
                    };
                    _context.Roles.Add(instructorRole);
                    _context.SaveChanges();
                }
                _userManager.AddToRoleAsync(user, instructorRole.Name!).Wait();
                // user.Roles.Add(instructorRole);
            }

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetInstructor), new { id = instructor.Id }, new
            {
                instructor.Id,
                instructor.Name,
                instructor.Email,
                DepartmentName = department.Name,
                instructor.CreatedAt,
                Message = "Instructor created successfully",
                UserAccountCreated = request.CreateUserAccount
            });
        }

        // PUT: api/instructor/instructors/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<object>> UpdateInstructor(int id, [FromBody] UpdateInstructorRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var instructor = await _context.Instructors
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound("Instructor not found");

            // Check if email is being changed and if it already exists
            if (request.Email != instructor.Email)
            {
                var existingInstructor = await _context.Instructors
                    .FirstOrDefaultAsync(i => i.Email == request.Email && i.Id != id);

                if (existingInstructor != null)
                    return BadRequest("Instructor with this email already exists");
            }

            // Check if department exists
            if (request.DepartmentId.HasValue)
            {
                var department = await _context.Departments
                    .FirstOrDefaultAsync(d => d.Id == request.DepartmentId.Value);

                if (department == null)
                    return NotFound("Department not found");

                instructor.DepartmentId = request.DepartmentId.Value;
            }

            instructor.Name = request.Name;
            instructor.Email = request.Email;

            await _context.SaveChangesAsync();

            return Ok(new
            {
                instructor.Id,
                instructor.Name,
                instructor.Email,
                Message = "Instructor updated successfully"
            });
        }

        // DELETE: api/instructor/instructors/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult<object>> DeleteInstructor(int id)
        {
            var instructor = await _context.Instructors
                .Include(i => i.Courses)
                .Include(i => i.Announcements)
                .FirstOrDefaultAsync(i => i.Id == id);

            if (instructor == null)
                return NotFound("Instructor not found");

            // Check if instructor has active courses or announcements
            if (instructor.Courses.Any() || instructor.Announcements.Any())
                return BadRequest("Cannot delete instructor with active courses or announcements");

            _context.Instructors.Remove(instructor);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "Instructor deleted successfully" });
        }

        // GET: api/instructor/instructors/departments
        [HttpGet("departments")]
        public async Task<ActionResult<object>> GetDepartments()
        {
            var departments = await _context.Departments
                .Select(d => new { d.Id, d.Name })
                .ToListAsync();

            return Ok(departments);
        }

        // POST: api/instructor/instructors/bulk-create
        [HttpPost("bulk-create")]
        public async Task<ActionResult<object>> BulkCreateInstructors([FromBody] BulkCreateInstructorsRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var results = new List<object>();
            var department = await _context.Departments
                .FirstOrDefaultAsync(d => d.Id == request.DepartmentId);

            if (department == null)
                return NotFound("Department not found");

            foreach (var instructorData in request.Instructors)
            {
                try
                {
                    // Check if email already exists
                    var existingInstructor = await _context.Instructors
                        .FirstOrDefaultAsync(i => i.Email == instructorData.Email);

                    if (existingInstructor != null)
                    {
                        results.Add(new
                        {
                            Email = instructorData.Email,
                            Status = "Failed",
                            Message = "Email already exists"
                        });
                        continue;
                    }

                    // Create instructor
                    var instructor = new Instructor
                    {
                        Name = instructorData.Name,
                        Email = instructorData.Email,
                        DepartmentId = request.DepartmentId,
                        CreatedAt = DateTime.Now
                    };

                    _context.Instructors.Add(instructor);

                    // Create user account if requested
                    if (request.CreateUserAccounts)
                    {
                        var user = new User
                        {
                            UserName = instructorData.Email,
                            NormalizedUserName = instructorData.Email.ToUpper(),
                            Email = instructorData.Email,
                            NormalizedEmail = instructorData.Email.ToUpper(),
                            PasswordHash = HashPassword(instructorData.Password ?? "DefaultPassword123!"),
                            SecurityStamp = Guid.NewGuid().ToString(),
                            ConcurrencyStamp = Guid.NewGuid().ToString(),
                            EmailConfirmed = true,
                            PhoneNumber = instructorData.PhoneNumber ?? "",
                            PhoneNumberConfirmed = false,
                            TwoFactorEnabled = false,
                            AccessFailedCount = 0
                        };

                        _context.Users.Add(user);

                        // Assign instructor role
                        var instructorRole = await _context.Roles
                            .FirstOrDefaultAsync(r => r.Name == "Instructor" || r.Name == "Faculty");

                        if (instructorRole == null)
                        {
                            instructorRole = new Role
                            {
                                Name = "Instructor",
                                NormalizedName = "INSTRUCTOR",
                                ConcurrencyStamp = Guid.NewGuid().ToString()
                            };
                            _context.Roles.Add(instructorRole);
                        }

                        // Roles are managed through Identity framework, not directly on User entity
                        // TODO: Implement proper role assignment using UserManager
                    }

                    results.Add(new
                    {
                        Email = instructorData.Email,
                        Status = "Success",
                        InstructorId = instructor.Id
                    });
                }
                catch (Exception ex)
                {
                    results.Add(new
                    {
                        Email = instructorData.Email,
                        Status = "Failed",
                        Message = ex.Message
                    });
                }
            }

            await _context.SaveChangesAsync();

            return Ok(new
            {
                TotalRequested = request.Instructors.Count,
                Results = results,
                Message = "Bulk creation completed"
            });
        }

        private static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }
    }

    public class CreateInstructorRequest
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public int DepartmentId { get; set; }

        public string? PhoneNumber { get; set; }

        public bool CreateUserAccount { get; set; } = false;

        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = "";
    }

    public class UpdateInstructorRequest
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public int? DepartmentId { get; set; }
    }

    public class BulkCreateInstructorsRequest
    {
        [Required]
        public int DepartmentId { get; set; }

        public bool CreateUserAccounts { get; set; } = false;

        [Required]
        public List<InstructorData> Instructors { get; set; } = new();
    }

    public class InstructorData
    {
        [Required]
        [StringLength(255)]
        public string Name { get; set; } = "";

        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        public string? PhoneNumber { get; set; }

        [StringLength(100, MinimumLength = 6)]
        public string Password { get; set; } = "";
    }
}
