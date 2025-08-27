using RtcWebApi.Areas.Assignment.Models.DTOs;

namespace RtcWebApi.Areas.Assignment.Services
{
    public interface IAssignmentService
    {
        Task<IEnumerable<AssignmentDto>> GetAllAssignmentsAsync();
        Task<AssignmentDto> GetAssignmentByIdAsync(Guid id);
        Task<RtcWebApi.Areas.AssignmentModels.Assignment> CreateAssignmentAsync(AssignmentCreateDto assignmentDto);
        Task<bool> UpdateAssignmentAsync(Guid id, AssignmentCreateDto assignmentDto);
        Task<bool> DeleteAssignmentAsync(Guid id);
        Task<IEnumerable<SubmissionDto>> GetSubmissionsForAssignmentAsync(Guid assignmentId);
        Task<SubmissionDto> GetSubmissionByIdAsync(Guid submissionId);
        Task<RtcWebApi.Areas.AssignmentModels.Submission> CreateSubmissionAsync(Guid assignmentId, SubmissionCreateDto submissionDto);
    }
}
