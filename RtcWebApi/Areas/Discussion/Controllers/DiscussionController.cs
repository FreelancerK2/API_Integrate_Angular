using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Discussion.Models;
using RtcWebApi.Areas.Discussion.Models.Dtos;
using RtcWebApi.Data;
using System;

namespace RtcWebApi.Areas.Discussion.Controllers
{
    [Area("Discussion")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class DiscussionController : ControllerBase
    {
        private readonly RtcWebApiDbContext _db;

        public DiscussionController(RtcWebApiDbContext db)
        {
            _db = db;
        }

        // List threads
        [HttpGet]
        public async Task<IActionResult> GetThreads()
        {
            var threads = await _db.DiscussionThreads
                .Include(t => t.Comments.Where(c => !c.IsHidden))
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return Ok(threads);
        }

        // Create thread (any authenticated user assumed student/instructor)
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateThread([FromBody] CreateThreadDto dto)
        {
            var user = User.Identity?.Name ?? "anonymous";
            var thread = new DiscussionThread
            {
                Title = dto.Title,
                Body = dto.Body,
                CreatedBy = user
            };
            _db.DiscussionThreads.Add(thread);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetThread), new { id = thread.Id }, thread);
        }

        // Get single thread with visible comments
        [HttpGet("{id}")]
        public async Task<IActionResult> GetThread(int id)
        {
            var thread = await _db.DiscussionThreads
                .Include(t => t.Comments.Where(c => !c.IsHidden))
                .FirstOrDefaultAsync(t => t.Id == id);
            if (thread == null) return NotFound();
            return Ok(thread);
        }

        // Add comment
        [HttpPost("{threadId}/comment")]
        [Authorize]
        public async Task<IActionResult> AddComment(int threadId, [FromBody] CreateCommentDto dto)
        {
            var thread = await _db.DiscussionThreads.FindAsync(threadId);
            if (thread == null) return NotFound();
            if (thread.IsClosed) return BadRequest("Thread is closed.");

            var user = User.Identity?.Name ?? "anonymous";
            var comment = new Comment
            {
                DiscussionThreadId = threadId,
                Content = dto.Content,
                CreatedBy = user
            };
            _db.Comments.Add(comment);
            await _db.SaveChangesAsync();
            return Ok(comment);
        }

        // Instructor: close/open thread
        [HttpPut("{threadId}/moderate/thread")]
        [Authorize(Policy = "RequireInstructor")]
        public async Task<IActionResult> ModerateThread(int threadId, [FromBody] ModerateThreadDto dto)
        {
            var thread = await _db.DiscussionThreads.FindAsync(threadId);
            if (thread == null) return NotFound();
            thread.IsClosed = dto.Close;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // Instructor: hide/show comment
        [HttpPut("moderate/comment/{commentId}")]
        [Authorize(Policy = "RequireInstructor")]
        public async Task<IActionResult> ModerateComment(int commentId, [FromBody] ModerateCommentDto dto)
        {
            var comment = await _db.Comments.FindAsync(commentId);
            if (comment == null) return NotFound();
            comment.IsHidden = dto.Hide;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
