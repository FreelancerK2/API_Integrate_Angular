using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RtcWebApi.Areas.Certificate.Exceptions;
using RtcWebApi.Areas.Certificate.Services;

namespace RtcWebApi.Areas.Certificate.Controllers
{
    [ApiController]
    [Area("Certificate")]
    [Route("api/[controller]")]
    [Authorize]
    public class CertificateController : Controller
    {
        private readonly ICertificateService _service;
        public CertificateController(ICertificateService service)
        {
            _service = service;
        }

        /// <summary>
        /// Lists all available certificates.
        /// </summary>
        /// <returns></returns>
        [HttpGet("list/")]
        public async Task<IActionResult> List()
        {
            try
            {
                var certificates = await _service.GetCertificatesAsync();
                return Ok(certificates);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates a new certificate.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost("generate/")]
        public async Task<IActionResult> Generate([FromBody] CreateCertificateDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.StudentName) || string.IsNullOrEmpty(dto.CourseName))
            {
                return BadRequest("Invalid certificate data.");
            }
            try
            {
                var certificate = await _service.GenerateCertificateAsync(dto);
                return Ok(certificate);
            }
            catch (TemplateNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return BadRequest($"Invalid paper size: {ex.Message}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error: {ex.Message}");

            }
        }

        /// <summary>
        /// Downloads the certificate by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet("download/{id:int}")]
        public async Task<IActionResult> Download(int id)
        {
            var fileBytes = await _service.DownloadCertificateAsync(id);
            if (fileBytes == null || fileBytes.Length == 0)
            {
                return NotFound("Certificate not found.");
            }
            return File(fileBytes, "application/pdf", $"{DateTime.UtcNow:yyyyMMddHHmmss} certificate_{id}.pdf");
        }

        /// <summary>
        /// Sends a certificate to the email address.
        /// </summary>
        /// <param name="id"></param>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpPost("send/{id:int}")]
        public async Task<IActionResult> Send(int id, [FromBody] string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest("Email is required.");
            }

            var result = await _service.SendCertificateAsync(id, email);
            if (!result)
            {
                return NotFound("Certificate not found or failed to send.");
            }
            return Ok("Certificate sent successfully.");
        }

        /// <summary>
        /// Deletes a certificate by its ID.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var certificate = await _service.DownloadCertificateAsync(id);
            if (certificate == null || certificate.Length == 0)
            {
                return NotFound("Certificate not found.");
            }
            var result = await _service.DeleteCertificateAsync(id);
            if (!result)
            {
                return BadRequest("Failed to delete the certificate.");
            }
            return Ok("Certificate deleted successfully.");
        }
    }
}
