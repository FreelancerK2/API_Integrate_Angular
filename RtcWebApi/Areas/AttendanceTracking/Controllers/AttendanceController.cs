using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RtcWebApi.Areas.AttendanceTracking.Models;
using RtcWebApi.Areas.AttendanceTracking.Models.DTOs;
using RtcWebApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RtcWebApi.Areas.AttendanceTracking.Controllers
{
    [Area("RtcWebApi")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceController : ControllerBase
    {
        private readonly RtcWebApiDbContext _context;

        public AttendanceController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        [HttpGet("list")]
        public async Task<ActionResult<IEnumerable<AttendanceDto>>> ListAttendance()
        {
            return await _context.TrackAttendances
                .Include(a => a.Session)
                .Include(a => a.User)
                .Select(a => new AttendanceDto
                {
                    Id = a.Id,
                    UserId = a.UserId,
                    UserName = a.User.UserName,
                    CheckInTime = a.CheckInTime,
                    SessionId = a.SessionId,
                    SessionName = a.Session.Name,
                    Status = a.Status
                })
                .ToListAsync();
        }
    }
}