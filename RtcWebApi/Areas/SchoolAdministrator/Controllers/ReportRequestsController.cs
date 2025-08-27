using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.SchoolAdministrator.Data;
using RtcWebApi.Areas.SchoolAdministrator.Models;
using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RtcWebApi.Areas.SchoolAdministrator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportRequestsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public ReportRequestsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/ReportRequests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReportRequestDto>>> GetReportRequests()
        {
            var reportRequests = await _context.ReportRequests
                .Include(r => r.Course) // include Course entity if needed
                .ToListAsync();

            return reportRequests.Select(r => r.ToDto()).ToList();
        }

        // GET: api/ReportRequests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ReportRequestDto>> GetReportRequest(int id)
        {
            var reportRequest = await _context.ReportRequests
                .Include(r => r.Course)
                .FirstOrDefaultAsync(r => r.ReportRequestId == id);

            if (reportRequest == null)
            {
                return NotFound();
            }

            return reportRequest.ToDto();
        }

        // PUT: api/ReportRequests/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutReportRequest(int id, ReportRequestDto dto)
        {
            if (id != dto.ReportRequestId)
            {
                return BadRequest();
            }

            var existing = await _context.ReportRequests
                .Include(r => r.Course)
                .FirstOrDefaultAsync(r => r.ReportRequestId == id);

            if (existing == null)
            {
                return NotFound();
            }

            // Map DTO back to entity
            var course = dto.CourseId.HasValue
                ? await _context.Courses.FindAsync(dto.CourseId.Value)
                : null;

            var updated = dto.ToEntity(course);

            // Update properties
            existing.RequestedById = updated.RequestedById;
            existing.Type = updated.Type;
            existing.Course = updated.Course;
            existing.RequestedAt = updated.RequestedAt;
            existing.Status = updated.Status;
            existing.OutputPath = updated.OutputPath;

            _context.Entry(existing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ReportRequestExists(id))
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

        // POST: api/ReportRequests
        [HttpPost]
        public async Task<ActionResult<ReportRequestDto>> PostReportRequest(ReportRequestDto dto)
        {
            Course? course = null;
            if (dto.CourseId.HasValue)
            {
                course = await _context.Courses.FindAsync(dto.CourseId.Value);
            }

            var reportRequest = dto.ToEntity(course);
            _context.ReportRequests.Add(reportRequest);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetReportRequest", new { id = reportRequest.ReportRequestId }, reportRequest.ToDto());
        }

        // DELETE: api/ReportRequests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReportRequest(int id)
        {
            var reportRequest = await _context.ReportRequests.FindAsync(id);
            if (reportRequest == null)
            {
                return NotFound();
            }

            _context.ReportRequests.Remove(reportRequest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ReportRequestExists(int id)
        {
            return _context.ReportRequests.Any(e => e.ReportRequestId == id);
        }
    }
}
