using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IRSearchEngine.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                status = "Healthy",
                service = "IR Search Engine API",
                timestamp = DateTime.UtcNow
            });
        }
    }
}
