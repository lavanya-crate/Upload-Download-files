using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace upload_download_file.Controllers
{
     [ApiController]
        [Route("api/[controller]")]
        public class RateLimitController : ControllerBase
        {
            [HttpGet("fixed")]
            [EnableRateLimiting("Fixed")] // applies Fixed window policy
            public IActionResult FixedLimit()
            {
                return Ok("This endpoint is limited: 5 requests per 10 seconds.");
            }

            [HttpGet("apikey")]
            [EnableRateLimiting("PerApiKey")] // applies per-API key policy
            public IActionResult ApiKeyLimit()
            {
                return Ok("This endpoint is limited per API key (10 requests/min).");
            }
        }
    }

