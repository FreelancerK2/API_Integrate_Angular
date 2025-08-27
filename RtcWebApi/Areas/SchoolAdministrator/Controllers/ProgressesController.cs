using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.SchoolAdministrator.Data;
using RtcWebApi.Areas.SchoolAdministrator.Models;
using RtcWebApi.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RtcWebApi.Areas.SchoolAdministrator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProgressesController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public ProgressesController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/Progresses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProgressDto>>> GetProgresses()
        {
            var progresses = await _context.Progresses
                .Include(p => p.Activity)
                .ToListAsync();

            // Map entities to DTOs
            var progressesDto = progresses.Select(p => p.ToDto());

            return Ok(progressesDto);
        }

        // GET: api/Progresses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ProgressDto>> GetProgress(int id)
        {
            var progress = await _context.Progresses
                .Include(p => p.Activity)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (progress == null)
            {
                return NotFound();
            }

            return progress.ToDto();
        }

        // PUT: api/Progresses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProgress(int id, ProgressDto progressDto)
        {
            if (id != progressDto.Id)
            {
                return BadRequest();
            }

            var progress = await _context.Progresses.FindAsync(id);
            if (progress == null)
                return NotFound();

            // Map DTO back to entity
            progress.UserId = progressDto.UserId;
            progress.ActivityId = progressDto.ActivityId;
            progress.Completed = progressDto.Completed;
            progress.CompletedAt = progressDto.CompletedAt;

            _context.Entry(progress).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProgressExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/Progresses
        [HttpPost]
        public async Task<ActionResult<ProgressDto>> PostProgress(ProgressDto progressDto)
        {
            var progress = progressDto.ToEntity();

            _context.Progresses.Add(progress);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProgress), new { id = progress.Id }, progress.ToDto());
        }

        // DELETE: api/Progresses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProgress(int id)
        {
            var progress = await _context.Progresses.FindAsync(id);
            if (progress == null)
            {
                return NotFound();
            }

            _context.Progresses.Remove(progress);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProgressExists(int id)
        {
            return _context.Progresses.Any(e => e.Id == id);
        }
    }
}
