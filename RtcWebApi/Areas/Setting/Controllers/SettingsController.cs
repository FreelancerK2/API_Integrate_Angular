using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Setting.Dtos;
using RtcWebApi.Areas.Setting.Models;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.Setting.Controllers
{
    [Area("Setting")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class SettingsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public SettingsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        [HttpGet("school")]
        public async Task<ActionResult<SchoolSetting>> GetSchoolSetting()
        {
            var data = await _context.SchoolSettings.FirstOrDefaultAsync();
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPut("school")]
        public async Task<IActionResult> UpdateSchoolSetting([FromBody] SchoolSettingDto dto)
        {
            var setting = await _context.SchoolSettings.FirstOrDefaultAsync();
            if (setting == null) return NotFound();

            setting.SchoolName = dto.SchoolName;
            setting.LogoUrl = dto.LogoUrl;
            setting.ContactEmail = dto.ContactEmail;
            setting.ContactPhone = dto.ContactPhone;
            setting.TimeZone = dto.TimeZone;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("terms")]
        public async Task<ActionResult<Terms>> GetTerms()
        {
            var data = await _context.Terms.FirstOrDefaultAsync();
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPut("terms")]
        public async Task<IActionResult> UpdateTerms([FromBody] TermsDto dto)
        {
            var terms = await _context.Terms.FirstOrDefaultAsync();
            if (terms == null) return NotFound();
            terms.Content = dto.Content;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet("contact")]
        public async Task<ActionResult<ContactInfo>> GetContact()
        {
            var data = await _context.ContactInfos.FirstOrDefaultAsync();
            return data is null ? NotFound() : Ok(data);
        }

        [HttpPut("contact")]
        public async Task<IActionResult> UpdateContact([FromBody] ContactDto dto)
        {
            var contact = await _context.ContactInfos.FirstOrDefaultAsync();
            if (contact == null) return NotFound();

            contact.Address = dto.Address;
            contact.Phone = dto.Phone;
            contact.Email = dto.Email;

            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}