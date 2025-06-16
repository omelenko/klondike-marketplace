using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Marketplace.Presentation.Controllers;

[ApiController]
[Route("api/test")]
[AllowAnonymous]
public class TestController : ControllerBase
{
    [HttpPost("upload")]
    public async Task<IActionResult> TestUpload()
    {
        try
        {
            Console.WriteLine("=== TEST UPLOAD START ===");
            Console.WriteLine($"Content-Type: {Request.ContentType}");
            Console.WriteLine($"Content-Length: {Request.ContentLength}");
            Console.WriteLine($"Has Form Content: {Request.HasFormContentType}");

            if (!Request.HasFormContentType)
            {
                return BadRequest(new { error = "Request must be multipart/form-data" });
            }

            var form = await Request.ReadFormAsync();
            var file = form.Files.FirstOrDefault();

            if (file == null)
            {
                return BadRequest(new { error = "No file provided" });
            }

            Console.WriteLine($"File received: {file.FileName}, {file.ContentType}, {file.Length} bytes");

            return Ok(new
            {
                success = true,
                fileName = file.FileName,
                contentType = file.ContentType,
                size = file.Length,
                message = "File received successfully"
            });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Test upload error: {ex.Message}");
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("ping")]
    public IActionResult Ping()
    {
        return Ok(new { message = "Test controller is working", timestamp = DateTime.UtcNow });
    }
}
