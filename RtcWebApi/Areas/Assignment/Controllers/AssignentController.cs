using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RtcWebApi.Areas.Assignment.Services;
using RtcWebApi.Areas.Assignment.Models.DTOs;
using RtcWebApi.Areas.AssignmentModels;

namespace RtcWebApi.Areas.Assignment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AssignmentController : ControllerBase
    {
        private readonly IAssignmentService _assignmentService;

        public AssignmentController(IAssignmentService assignmentService)
        {
            _assignmentService = assignmentService;
        }

        // GET: api/assignment
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAssignments()
        {
            var assignments = await _assignmentService.GetAllAssignmentsAsync();
            return Ok(assignments);
        }

        // GET: api/assignment/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AssignmentDto>> GetAssignment(Guid id)
        {
            var assignment = await _assignmentService.GetAssignmentByIdAsync(id);

            if (assignment == null)
            {
                return NotFound();
            }

            return assignment;
        }

        // POST: api/assignment
        [HttpPost]
        public async Task<ActionResult<AssignmentDto>> CreateAssignment(AssignmentCreateDto assignmentDto)
        {
            var assignment = await _assignmentService.CreateAssignmentAsync(assignmentDto);
            return CreatedAtAction(nameof(GetAssignment), new { id = assignment.Id }, assignment);
        }

        // PUT: api/assignment/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAssignment(Guid id, AssignmentCreateDto assignmentDto)
        {
            var result = await _assignmentService.UpdateAssignmentAsync(id, assignmentDto);
            if (!result) return NotFound();
            return NoContent();
        }

        // DELETE: api/assignment/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAssignment(Guid id)
        {
            var result = await _assignmentService.DeleteAssignmentAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // GET: api/assignment/5/submissions
        [HttpGet("{assignmentId}/submissions")]
        public async Task<ActionResult<IEnumerable<SubmissionDto>>> GetSubmissionsForAssignment(Guid assignmentId)
        {
            var submissions = await _assignmentService.GetSubmissionsForAssignmentAsync(assignmentId);
            return Ok(submissions);
        }

        // GET: api/assignment/submissions/5
        [HttpGet("submissions/{submissionId}")]
        public async Task<ActionResult<SubmissionDto>> GetSubmission(Guid submissionId)
        {
            var submission = await _assignmentService.GetSubmissionByIdAsync(submissionId);
            if (submission == null) return NotFound();
            return submission;
        }

        // POST: api/assignment/5/submissions
        [HttpPost("{assignmentId}/submissions")]
        public async Task<ActionResult<SubmissionDto>> CreateSubmission(Guid assignmentId, SubmissionCreateDto submissionDto)
        {
            var submission = await _assignmentService.CreateSubmissionAsync(assignmentId, submissionDto);
            if (submission == null) return BadRequest("Assignment not found");
            return CreatedAtAction(nameof(GetSubmission), new { submissionId = submission.Id }, submission);
        }
    }
}