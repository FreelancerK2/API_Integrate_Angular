using RtcWebApi.Areas.Assignment.Models.DTOs;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.Assignment.Services
{
    public class AssignmentService : IAssignmentService
    {
        private readonly RtcWebApiDbContext _context;

        public AssignmentService(RtcWebApiDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AssignmentDto>> GetAllAssignmentsAsync()
        {
            return await _context.Assignments
                .Select(a => new AssignmentDto
                {
                    Id = a.Id,
                    Title = a.Title,
                    Description = a.Description,
                    DueDate = a.DueDate,
                    CreatedDate = a.CreatedDate,
                    Instructions = a.Instructions,
                    SubmissionCount = a.Submissions.Count
                })
                .ToListAsync();
        }

        public async Task<AssignmentDto> GetAssignmentByIdAsync(Guid id)
        {
            var assignment = await _context.Assignments
                .Include(a => a.Submissions)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (assignment == null) return null;

            return new AssignmentDto
            {
                Id = assignment.Id,
                Title = assignment.Title,
                Description = assignment.Description,
                DueDate = assignment.DueDate,
                CreatedDate = assignment.CreatedDate,
                Instructions = assignment.Instructions,
                SubmissionCount = assignment.Submissions.Count
            };
        }

        public async Task<RtcWebApi.Areas.AssignmentModels.Assignment> CreateAssignmentAsync(AssignmentCreateDto assignmentDto)
        {
            var assignment = new RtcWebApi.Areas.AssignmentModels.Assignment
            {
                Title = assignmentDto.Title,
                Description = assignmentDto.Description,
                DueDate = assignmentDto.DueDate,
                Instructions = assignmentDto.Instructions
            };

            _context.Assignments.Add(assignment);
            await _context.SaveChangesAsync();
            return assignment;
        }

        public async Task<bool> UpdateAssignmentAsync(Guid id, AssignmentCreateDto assignmentDto)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null) return false;

            assignment.Title = assignmentDto.Title;
            assignment.Description = assignmentDto.Description;
            assignment.DueDate = assignmentDto.DueDate;
            assignment.Instructions = assignmentDto.Instructions;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAssignmentAsync(Guid id)
        {
            var assignment = await _context.Assignments.FindAsync(id);
            if (assignment == null) return false;

            _context.Assignments.Remove(assignment);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<SubmissionDto>> GetSubmissionsForAssignmentAsync(Guid assignmentId)
        {
            return await _context.Submissions
                        .Where(s => s.AssignmentId == assignmentId)
                        .Select(s => new SubmissionDto
                        {
                            Id = s.Id,
                            AssignmentId = s.AssignmentId,
                            StudentId = s.StudentId,
                            SubmissionDate = s.SubmissionDate,
                            TextSubmission = s.TextSubmission,
                            Comments = s.Comments,
                        })
                        .ToListAsync();
        }

        public async Task<SubmissionDto> GetSubmissionByIdAsync(Guid submissionId)
        {
            var submission = await _context.Submissions.FindAsync(submissionId);
            if (submission == null) return null;

            return new SubmissionDto
            {
                Id = submission.Id,
                AssignmentId = submission.AssignmentId,
                StudentId = submission.StudentId,
                SubmissionDate = submission.SubmissionDate,
                TextSubmission = submission.TextSubmission,
                Comments = submission.Comments
            };
        }

        public async Task<RtcWebApi.Areas.AssignmentModels.Submission> CreateSubmissionAsync(Guid assignmentId, SubmissionCreateDto submissionDto)
        {
            var assignment = await _context.Assignments.FindAsync(assignmentId);
            if (assignment == null) return null;
            if (submissionDto.File == null)
            {
                throw new ArgumentException("A file must be provided.");
            }
            string filePath = Path.Combine("uploads", submissionDto.File.FileName);
            if (submissionDto.File != null)
            {
                // Ensure the uploads directory exists
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await submissionDto.File.CopyToAsync(stream);
                }
            }

            var submission = new RtcWebApi.Areas.AssignmentModels.Submission
            {
                AssignmentId = assignmentId,
                StudentId = submissionDto.StudentId,
                TextSubmission = submissionDto.TextSubmission,
                FileName = submissionDto.File.FileName,
                FilePath = filePath,
                Comments = submissionDto.Comments
            };

            _context.Submissions.Add(submission);
            await _context.SaveChangesAsync();
            return submission;
        }
    }
}