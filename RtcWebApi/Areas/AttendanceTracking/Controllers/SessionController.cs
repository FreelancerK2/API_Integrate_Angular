using System;
using System.Threading.Tasks;
using RtcWebApi.Areas.AttendanceTracking.Models;
using RtcWebApi.Areas.AttendanceTracking.Models.DTOs;
using RtcWebApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RtcWebApi.Areas.AttendanceTracking.Controllers
{
    [Area("AttendanceTracking")]
    [Route("/api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class SessionsController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public SessionsController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<Session> CreateSession([FromBody] CreateSessionDto dto)
        {
            var session = new Session
            {
                Date = dto.Date,
                StartTime = dto.StartTime,
                EndTime = dto.EndTime,
                Name = dto.Name,
                Description = dto.Description
            };

            _context.Sessions.Add(session);
            await _context.SaveChangesAsync();

            return session;
        }

        private object GetSession()
        {
            throw new NotImplementedException();
        }
    }
}