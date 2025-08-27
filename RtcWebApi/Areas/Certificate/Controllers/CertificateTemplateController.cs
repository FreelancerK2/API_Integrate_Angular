using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RtcWebApi.Areas.Certificate.Enums;
using RtcWebApi.Data;

namespace RtcWebApi.Areas.Certificate.Controllers
{
    [ApiController]
    [Area("Certificate")]
    [Route("api/[controller]")]
    [Authorize]
    public class CertificateTemplateController : Controller
    {
        private readonly RtcWebApiDbContext _context;
        public CertificateTemplateController(RtcWebApiDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lists all certificate templates.
        /// </summary>
        /// <returns></returns>
        [HttpGet("list/")]
        public async Task<IActionResult> GetTemplates()
        {
            var templates = await _context.CertificateTemplates.ToListAsync();
            return Ok(templates);
        }


        /// <summary>
        /// Creates a new certificate template with the provided data.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("create/")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateTemplate(CreateTemplateRequest request)
        {
            var validationResult = ValidateData.ValidateImageFile(request.Image);
            if (!validationResult)
                return BadRequest("Invalid image file.");

            if (string.IsNullOrWhiteSpace(request.TemplateName))
                return BadRequest("Template name is required.");

            if (!ValidateData.ValidatePaperSize(request.PaperSize))
                return BadRequest("Invalid paper size.");

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string folderPath = Path.Combine(localAppData, "RtcWebApi", "images");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            string imagePath = Path.Combine(folderPath, $"{request.TemplateName}.png");

            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await request.Image.CopyToAsync(stream);
            }

            var certificateTemplate = new Models.CertificateTemplate
            {
                TemplateName = request.TemplateName,
                PaperSize = request.PaperSize,
                ImagePath = imagePath
            };

            _context.CertificateTemplates.Add(certificateTemplate);
            _context.SaveChanges();

            return Ok(new { Id = certificateTemplate.Id, Message = "Template created successfully." });
        }

        /// <summary>
        /// Updates a template by its ID with a new data. 
        /// </summary>
        /// <param name="id"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdateTemplate(int id, UpdateTemplateRequest request)
        {
            var template = await _context.CertificateTemplates.FindAsync(id);
            if (template == null)
            {
                return NotFound("Template not found.");
            }

            // updating properties of the template
            var validationResult = ValidateData.ValidateImageFile(request.Image);
            if (!validationResult)
                return BadRequest("Invalid image file.");

            if (string.IsNullOrWhiteSpace(request.TemplateName))
                return BadRequest("Template name is required.");

            if (!ValidateData.ValidatePaperSize(request.PaperSize))
                return BadRequest("Invalid paper size.");

            // delete existing image
            if (System.IO.File.Exists(template.ImagePath))
            {
                System.IO.File.Delete(template.ImagePath);
            }

            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string folderPath = Path.Combine(localAppData, "RtcWebApi", "images");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            string imagePath = Path.Combine(folderPath, $"{template.TemplateName}.png");
            using (var stream = new FileStream(imagePath, FileMode.Create))
            {
                await request.Image.CopyToAsync(stream);
            }

            template.TemplateName = request.TemplateName;
            template.PaperSize = request.PaperSize;
            template.ImagePath = imagePath;

            _context.CertificateTemplates.Update(template);
            await _context.SaveChangesAsync();

            return Ok("Template updated successfully.");
        }

        /// <summary>
        /// Deletes a template by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> DeleteTemplate(int id)
        {
            var template = await _context.CertificateTemplates.FindAsync(id);
            if (template == null)
            {
                return NotFound("Template not found.");
            }

            _context.CertificateTemplates.Remove(template);
            await _context.SaveChangesAsync();

            if (System.IO.File.Exists(template.ImagePath))
            {
                System.IO.File.Delete(template.ImagePath);
            }

            return Ok("Template deleted successfully.");
        }
    }


    public class CreateTemplateRequest
    {
        public required IFormFile Image { get; set; }
        public string TemplateName { get; set; } = "";
        /// <summary>
        /// A4 (Portrait): 0, Tabloid (Landscape): 1
        /// </summary>
        public PaperSizeType PaperSize { get; set; }
    }

    public class UpdateTemplateRequest
    {
        public required IFormFile Image { get; set; }
        public string TemplateName { get; set; } = "";
        /// <summary>
        /// A4 (Portrait): 0, Tabloid (Landscape): 1
        /// </summary>
        public PaperSizeType PaperSize { get; set; }
    }

    public class ValidateData
    {
        static public bool ValidateImageFile(IFormFile image)
        {
            if (image == null || image.Length == 0)
                return false;

            if (!image.ContentType.StartsWith("image/"))
                return false;

            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(image.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
                return false;

            const long maxFileSize = 50 * 1024 * 1024; // 50MB
            if (image.Length > maxFileSize)
                return false;

            return true;
        }

        static public bool ValidatePaperSize(PaperSizeType paperSize)
        {
            var allowedPaperSizes = new[] { PaperSizeType.A4, PaperSizeType.Tabloid };
            return allowedPaperSizes.Contains(paperSize);
        }
    }
}