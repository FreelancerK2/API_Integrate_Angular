using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.SchoolAdministrator.Data;
using RtcWebApi.Areas.SchoolAdministrator.Models;
using RtcWebApi.Areas.TeacherActivity.Models;
using RtcWebApi.Data;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RtcWebApi.Areas.SchoolAdministrator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InvitationsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public InvitationsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        // GET: api/Invitations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvitationDto>>> GetInvitations()
        {
            var invitations = await _context.Invitations
                .Include(i => i.Course) // Include Course
                .ToListAsync();

            var invitationsDto = invitations.Select(i => InvitationMapper.ToDto(i));

            return Ok(invitationsDto);
        }

        // GET: api/Invitations/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InvitationDto>> GetInvitation(int id)
        {
            var invitation = await _context.Invitations
                .Include(i => i.Course)
                .FirstOrDefaultAsync(i => i.InvitationId == id);

            if (invitation == null)
                return NotFound();

            return InvitationMapper.ToDto(invitation);
        }

        // POST: api/Invitations
        [HttpPost]
        public async Task<ActionResult<InvitationDto>> PostInvitation(InvitationDto invitationDto)
        {
            // Retrieve the Course entity
            var course = await _context.Courses.FindAsync(invitationDto.CourseId);
            if (course == null)
                return BadRequest("Invalid CourseId");

            var invitation = InvitationMapper.ToEntity(invitationDto, course);

            _context.Invitations.Add(invitation);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetInvitation), new { id = invitation.InvitationId },
                InvitationMapper.ToDto(invitation));
        }

        // PUT: api/Invitations/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInvitation(int id, InvitationDto invitationDto)
        {
            if (id != invitationDto.InvitationId)
                return BadRequest();

            var invitation = await _context.Invitations
                .Include(i => i.Course)
                .FirstOrDefaultAsync(i => i.InvitationId == id);

            if (invitation == null)
                return NotFound();

            // Map DTO to entity fields
            invitation.Email = invitationDto.Email;
            invitation.Role = invitationDto.Role;
            invitation.Accepted = invitationDto.Accepted;
            invitation.AcceptedAt = invitationDto.AcceptedAt;
            invitation.Token = invitationDto.Token;

            var course = await _context.Courses.FindAsync(invitationDto.CourseId);
            if (course != null)
                invitation.Course = course;

            _context.Entry(invitation).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Invitations.Any(e => e.InvitationId == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/Invitations/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInvitation(int id)
        {
            var invitation = await _context.Invitations.FindAsync(id);
            if (invitation == null)
                return NotFound();

            _context.Invitations.Remove(invitation);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
