using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.LeavesManagement.Models;
using RtcWebApi.Data;

[Route("api/[controller]")]
[Area("LeavesManagement")]
[ApiController]
[Authorize]
public class LeaveController : ControllerBase
{
    private readonly RtcWebApiDbContext _context;

    public LeaveController(RtcWebApiDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateLeave([FromForm] LeaveDTO leaveDTO)
    {
        if (leaveDTO == null)
            return BadRequest("Leave data is required.");

        var model = new Leave
        {
            User = leaveDTO.User,
            RequestDate = leaveDTO.RequestDate,
            StartDate = leaveDTO.StartDate,
            EndDate = leaveDTO.EndDate,
            Reason = leaveDTO.Reason,
            ApprovedBy = leaveDTO.ApprovedBy,
            Status = leaveDTO.Status,
        };

        // Handle attachment
        if (leaveDTO.Attachment != null && leaveDTO.Attachment.Length > 0)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var safeFileName = Path.GetFileName(leaveDTO.Attachment.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}_{safeFileName}";
            var filePath = Path.Combine(uploadPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await leaveDTO.Attachment.CopyToAsync(stream);

            model.Attachment = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
        }

        _context.Leaves.Add(model);
        await _context.SaveChangesAsync();

        return Ok(new
        {
            model.Id,
            model.User,
            model.StartDate,
            model.EndDate,
            model.Status,
            AttachmentUrl = model.Attachment
        });
    }

    //Get all
    [HttpGet]
    public async Task<IActionResult> GetAllLeaves()
    {
        var leaves = await _context.Leaves.ToListAsync();
        return Ok(leaves);
    }

    //Get by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetLeaveById(int id)
    {
        var leave = await _context.Leaves.FindAsync(id);
        if (leave == null)
            return NotFound();

        return Ok(leave);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLeave(int id, [FromForm] LeaveDTO leaveDTO)
    {
        var leave = await _context.Leaves.FindAsync(id);
        if (leave == null)
            return NotFound();

        leave.User = leaveDTO.User;
        leave.RequestDate = leaveDTO.RequestDate;
        leave.StartDate = leaveDTO.StartDate;
        leave.EndDate = leaveDTO.EndDate;
        leave.Reason = leaveDTO.Reason;
        leave.ApprovedBy = leaveDTO.ApprovedBy;
        leave.Status = leaveDTO.Status;

        // Handle attachment update
        if (leaveDTO.Attachment != null && leaveDTO.Attachment.Length > 0)
        {
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var safeFileName = Path.GetFileName(leaveDTO.Attachment.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}_{safeFileName}";
            var filePath = Path.Combine(uploadPath, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
                await leaveDTO.Attachment.CopyToAsync(stream);

            // Optionally: delete old file
            if (!string.IsNullOrEmpty(leave.Attachment))
            {
                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", leave.Attachment);
                if (System.IO.File.Exists(oldFilePath))
                    System.IO.File.Delete(oldFilePath);
            }

            leave.Attachment = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");
        }

        _context.Leaves.Update(leave);
        await _context.SaveChangesAsync();

        return Ok(leave);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLeave(int id)
    {
        var leave = await _context.Leaves.FindAsync(id);
        if (leave == null)
            return NotFound();

        // Optionally: delete attachment file
        if (!string.IsNullOrEmpty(leave.Attachment))
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", leave.Attachment);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        _context.Leaves.Remove(leave);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

