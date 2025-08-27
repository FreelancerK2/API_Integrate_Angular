using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RtcWebApi.Areas.CourseMaterial.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.CourseMaterial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ModuleController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public ModuleController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/module
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Module>>> GetModules()
        {
            return await _context.Modules
                .Include(m => m.Course)
                .Include(m => m.CourseMaterials)
                .Where(m => m.IsActive)
                .OrderBy(m => m.Order)
                .ToListAsync();
        }

        // GET: api/module/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Module>> GetModule(string id)
        {
            var module = await _context.Modules
                .Include(m => m.Course)
                .Include(m => m.CourseMaterials)
                .FirstOrDefaultAsync(m => m.Id == id && m.IsActive);

            if (module == null)
            {
                return NotFound();
            }

            return module;
        }

        // GET: api/module/course/{courseId}
        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<IEnumerable<Module>>> GetModulesByCourse(int courseId)
        {
            return await _context.Modules
                .Include(m => m.CourseMaterials)
                .Where(m => m.CourseId == courseId && m.IsActive)
                .OrderBy(m => m.Order)
                .ToListAsync();
        }

        // POST: api/module
        [HttpPost]
        public async Task<ActionResult<Module>> CreateModule(Module module)
        {
            module.Id = Guid.NewGuid().ToString();
            module.CreatedDate = DateTime.UtcNow;
            module.IsActive = true;

            _context.Modules.Add(module);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetModule), new { id = module.Id }, module);
        }

        // PUT: api/module/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateModule(string id, Module module)
        {
            if (id != module.Id)
            {
                return BadRequest();
            }

            var existingModule = await _context.Modules.FindAsync(id);
            if (existingModule == null)
            {
                return NotFound();
            }

            existingModule.Name = module.Name;
            existingModule.Description = module.Description;
            existingModule.Order = module.Order;
            existingModule.CourseId = module.CourseId;
            existingModule.IsActive = module.IsActive;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ModuleExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/module/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteModule(string id)
        {
            var module = await _context.Modules.FindAsync(id);
            if (module == null)
            {
                return NotFound();
            }

            module.IsActive = false;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ModuleExists(string id)
        {
            return _context.Modules.Any(e => e.Id == id);
        }
    }
}
