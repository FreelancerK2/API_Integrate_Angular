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
    public class LearningPathsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public LearningPathsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/LearningPaths
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LearningPathDto>>> GetLearningPaths()
        {
            var learningPaths = await _context.LearningPaths
                .Include(lp => lp.Items) // Include navigation property
                .ThenInclude(li => li.Activity) // Include related Activity if needed
                .ToListAsync();

            return LearningPathMapper.ToDto(learningPaths);
        }

        // GET: api/LearningPaths/5
        [HttpGet("{id}")]
        public async Task<ActionResult<LearningPathDto>> GetLearningPath(int id)
        {
            var learningPath = await _context.LearningPaths
                .Include(lp => lp.Items)
                .ThenInclude(li => li.Activity)
                .FirstOrDefaultAsync(lp => lp.Id == id);

            if (learningPath == null)
                return NotFound();

            return LearningPathMapper.ToDto(learningPath);
        }

        // PUT: api/LearningPaths/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutLearningPath(int id, LearningPath learningPath)
        {
            if (id != learningPath.Id)
                return BadRequest();

            _context.Entry(learningPath).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!LearningPathExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // POST: api/LearningPaths
        [HttpPost]
        public async Task<ActionResult<LearningPathDto>> PostLearningPath(LearningPath learningPath)
        {
            _context.LearningPaths.Add(learningPath);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLearningPath), new { id = learningPath.Id }, LearningPathMapper.ToDto(learningPath));
        }

        // DELETE: api/LearningPaths/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLearningPath(int id)
        {
            var learningPath = await _context.LearningPaths.FindAsync(id);
            if (learningPath == null)
                return NotFound();

            _context.LearningPaths.Remove(learningPath);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool LearningPathExists(int id)
        {
            return _context.LearningPaths.Any(e => e.Id == id);
        }
    }
}
