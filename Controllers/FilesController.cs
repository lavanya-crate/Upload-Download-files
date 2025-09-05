using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace upload_download_file.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilesController : ControllerBase
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly string _uploadPath;

        public FilesController(IWebHostEnvironment hostingEnvironment)
        {
            _hostingEnvironment = hostingEnvironment;
            _uploadPath = Path.Combine(_hostingEnvironment.ContentRootPath, "uploads");
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }
        [HttpPost("upload")]
        [Authorize(Policy = "CanUploadFiles")]
        [EnableRateLimiting("Fixed")]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File not selected.");
            }

            var filePath = Path.Combine(_uploadPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return Ok(new { message = "File uploaded successfully." });
        }

        [HttpGet("download")]
        [EnableRateLimiting("Fixed")]
        [Authorize(Policy = "CanDownloadFiles")] 
        public IActionResult Download([FromQuery] string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return BadRequest("File name not provided.");
            }

            var filePath = Path.Combine(_uploadPath, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound("File not found.");
            }

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            var mimeType = "application/octet-stream"; 

            Response.Headers.Add("Content-Disposition", $"attachment; filename=\"{fileName}\"");

            return File(fileBytes, mimeType);
        }

        [HttpGet("list")]
        [Authorize(Policy = "CanDownloadFiles")]
        public IActionResult ListFiles()
        {
            try
            {
                var files = Directory.GetFiles(_uploadPath)
                    .Select(f => new
                    {
                        fileName = Path.GetFileName(f),
                        size = new FileInfo(f).Length,
                        created = System.IO.File.GetCreationTime(f)
                    })
                    .ToList();

                return Ok(files);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An error occurred while listing files." });
            }
        }
}
}
