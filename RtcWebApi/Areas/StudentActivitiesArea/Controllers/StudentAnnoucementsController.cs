using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.StudentActivitiesArea.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.StudentActivitiesArea.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class StudentAnnoucementsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public StudentAnnoucementsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/StudentAnnoucements
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Annoucement>>> GetAnnoucement()
        {
            return await _context.Annoucement.ToListAsync();
        }

        // GET: api/StudentAnnoucements/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Annoucement>> GetAnnoucement(int id)
        {
            var annoucement = await _context.Annoucement.FindAsync(id);

            if (annoucement == null)
            {
                return NotFound();
            }

            return annoucement;
        }

        // PUT: api/StudentAnnoucements/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAnnoucement(int id, Annoucement annoucement)
        {
            if (id != annoucement.Id)
            {
                return BadRequest();
            }

            _context.Entry(annoucement).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AnnoucementExists(id))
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

        // POST: api/StudentAnnoucements
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Annoucement>> PostAnnoucement(Data.AnnoucementDto annoucementDto)
        {
            var annoucement = annoucementDto.ToAnnoucement();
            _context.Annoucement.Add(annoucement);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetAnnoucement", new { id = annoucement.Id }, annoucement);
        }

        // DELETE: api/StudentAnnoucements/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAnnoucement(int id)
        {
            var annoucement = await _context.Annoucement.FindAsync(id);
            if (annoucement == null)
            {
                return NotFound();
            }

            _context.Annoucement.Remove(annoucement);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AnnoucementExists(int id)
        {
            return _context.Annoucement.Any(e => e.Id == id);
        }
    }
}
