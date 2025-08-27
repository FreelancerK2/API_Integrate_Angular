using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using RtcWebApi.Areas.CourseMaterial.Services;
using RtcWebApi.Areas.CourseMaterial.Models.DTOs;

namespace RtcWebApi.Areas.CourseMaterial.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CourseMaterialController : ControllerBase
    {
        private readonly ICourseMaterialService _courseMaterialService;

        public CourseMaterialController(ICourseMaterialService courseMaterialService)
        {
            _courseMaterialService = courseMaterialService;
        }

        // GET: api/coursematerial
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CourseMaterialDto>>> GetCourseMaterials()
        {
            var courseMaterials = await _courseMaterialService.GetAllCourseMaterialsAsync();
            return Ok(courseMaterials);
        }

        // GET: api/coursematerial/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CourseMaterialDto>> GetCourseMaterial(Guid id)
        {
            var courseMaterial = await _courseMaterialService.GetCourseMaterialByIdAsync(id);

            if (courseMaterial == null)
            {
                return NotFound();
            }

            // Increment view count when material is viewed
            await _courseMaterialService.IncrementViewCountAsync(id);

            return courseMaterial;
        }

        // GET: api/coursematerial/course/{courseId}
        [HttpGet("course/{courseId}")]
        public async Task<ActionResult<IEnumerable<CourseMaterialDto>>> GetCourseMaterialsByCourse(int courseId)
        {
            var courseMaterials = await _courseMaterialService.GetCourseMaterialsByCourseAsync(courseId);
            return Ok(courseMaterials);
        }

        // GET: api/coursematerial/module/{moduleId}
        [HttpGet("module/{moduleId}")]
        public async Task<ActionResult<IEnumerable<CourseMaterialDto>>> GetCourseMaterialsByModule(string moduleId)
        {
            var courseMaterials = await _courseMaterialService.GetCourseMaterialsByModuleAsync(moduleId);
            return Ok(courseMaterials);
        }

        // GET: api/coursematerial/format/{fileFormat}
        [HttpGet("format/{fileFormat}")]
        public async Task<ActionResult<IEnumerable<CourseMaterialDto>>> GetCourseMaterialsByFormat(string fileFormat)
        {
            var courseMaterials = await _courseMaterialService.GetCourseMaterialsByFormatAsync(fileFormat);
            return Ok(courseMaterials);
        }

        // POST: api/coursematerial
        [HttpPost]
        public async Task<ActionResult<CourseMaterialDto>> CreateCourseMaterial(CreateCourseMaterialDto createDto)
        {
            var courseMaterial = await _courseMaterialService.CreateCourseMaterialAsync(createDto);
            return CreatedAtAction(nameof(GetCourseMaterial), new { id = courseMaterial.Id }, courseMaterial);
        }

        // PUT: api/coursematerial/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourseMaterial(Guid id, UpdateCourseMaterialDto updateDto)
        {
            var result = await _courseMaterialService.UpdateCourseMaterialAsync(id, updateDto);
            if (!result) return NotFound();
            return NoContent();
        }

        // DELETE: api/coursematerial/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourseMaterial(Guid id)
        {
            var result = await _courseMaterialService.DeleteCourseMaterialAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        // GET: api/coursematerial/5/download
        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadCourseMaterial(Guid id)
        {
            var courseMaterial = await _courseMaterialService.GetCourseMaterialByIdAsync(id);
            if (courseMaterial == null)
                return NotFound();

            var filePath = await _courseMaterialService.GetFileUrlAsync(id);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
                return NotFound("File not found");

            // Increment download count
            await _courseMaterialService.IncrementDownloadCountAsync(id);

            var fileName = courseMaterial.FileName ?? Path.GetFileName(filePath);
            var contentType = GetContentType(courseMaterial.FileFormat);

            return PhysicalFile(filePath, contentType, fileName);
        }

        // GET: api/coursematerial/5/preview
        [HttpGet("{id}/preview")]
        public async Task<IActionResult> PreviewCourseMaterial(Guid id)
        {
            var courseMaterial = await _courseMaterialService.GetCourseMaterialByIdAsync(id);
            if (courseMaterial == null)
                return NotFound();

            var filePath = await _courseMaterialService.GetFileUrlAsync(id);
            if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
                return NotFound("File not found");

            // Increment view count
            await _courseMaterialService.IncrementViewCountAsync(id);

            var contentType = GetContentType(courseMaterial.FileFormat);

            // For preview, we return the file with inline disposition
            return PhysicalFile(filePath, contentType);
        }

        // GET: api/coursematerial/5/thumbnail
        [HttpGet("{id}/thumbnail")]
        public async Task<IActionResult> GetThumbnail(Guid id)
        {
            var thumbnailPath = await _courseMaterialService.GetThumbnailUrlAsync(id);
            if (string.IsNullOrEmpty(thumbnailPath) || !System.IO.File.Exists(thumbnailPath))
                return NotFound("Thumbnail not found");

            return PhysicalFile(thumbnailPath, "image/jpeg");
        }

        // POST: api/coursematerial/5/upload
        [HttpPost("{id}/upload")]
        public async Task<IActionResult> UploadFile(Guid id, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file provided");

            var courseMaterial = await _courseMaterialService.GetCourseMaterialByIdAsync(id);
            if (courseMaterial == null)
                return NotFound();

            // Validate file format
            var allowedFormats = new[] { "PDF", "PPT", "PPTX", "DOC", "DOCX", "JPG", "JPEG", "PNG", "GIF", "MP3", "MP4", "AVI", "MOV" };
            var fileExtension = Path.GetExtension(file.FileName).ToUpper().TrimStart('.');

            if (!allowedFormats.Contains(fileExtension))
                return BadRequest("File format not supported");

            // Create uploads directory if it doesn't exist
            var uploadsPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "coursematerials");
            Directory.CreateDirectory(uploadsPath);

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Update course material with file information
            var updateDto = new UpdateCourseMaterialDto
            {
                Title = courseMaterial.Title,
                Description = courseMaterial.Description,
                CourseId = courseMaterial.CourseId,
                ModuleId = courseMaterial.ModuleId,
                IsActive = courseMaterial.IsActive,
                IsPublic = courseMaterial.IsPublic
            };

            await _courseMaterialService.UpdateCourseMaterialAsync(id, updateDto);

            return Ok(new { message = "File uploaded successfully", fileName = fileName });
        }

        private string GetContentType(string fileFormat)
        {
            return fileFormat.ToUpper() switch
            {
                "PDF" => "application/pdf",
                "PPT" => "application/vnd.ms-powerpoint",
                "PPTX" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                "DOC" => "application/msword",
                "DOCX" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                "JPG" or "JPEG" => "image/jpeg",
                "PNG" => "image/png",
                "GIF" => "image/gif",
                "MP3" => "audio/mpeg",
                "MP4" => "video/mp4",
                "AVI" => "video/x-msvideo",
                "MOV" => "video/quicktime",
                _ => "application/octet-stream"
            };
        }
    }
}
