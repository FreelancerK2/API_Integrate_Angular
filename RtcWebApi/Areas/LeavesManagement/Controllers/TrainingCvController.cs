using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.LeavesManagement.Models;
using RtcWebApi.Data;

[Route("api/[controller]")]
[Area("LeavesManagement")]
[ApiController]
[Authorize]
public class TrainingCvController : ControllerBase
{
    private readonly RtcWebApiDbContext _context;

    public TrainingCvController(RtcWebApiDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> CreateOrUpdate(trainingcvDTO model)
    {
        var existing = await _context.TrainingCvs.FirstOrDefaultAsync(x => x.UserId == model.UserId);
        if (existing != null)
        {
            existing.Qualifications = model.Qualifications;
            existing.Experience = model.Experience;
            existing.ContactDetails = model.ContactDetails;
        }
        else
        {
            var trianingCv = new TrainingCv
            {
                UserId = model.UserId,
                Qualifications = model.Qualifications,
                Experience = model.Experience,
                ContactDetails = model.ContactDetails
            };
            _context.TrainingCvs.Add(trianingCv);
        }

        await _context.SaveChangesAsync();
        return Ok(model);
    }

    //Get all
    [HttpGet]
    public async Task<IActionResult> GetAllTrainingCvs()
    {
        var leaves = await _context.TrainingCvs.ToListAsync();
        return Ok(leaves);
    }

    //Get by ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetTrainingCvById(int id)
    {
        var leave = await _context.TrainingCvs.FindAsync(id);
        if (leave == null)
            return NotFound();

        return Ok(leave);
    }

    //Delete by ID
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTrainingCv(int id)
    {
        var trainingCv = await _context.TrainingCvs.FindAsync(id);
        if (trainingCv == null)
            return NotFound();
        _context.TrainingCvs.Remove(trainingCv);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
