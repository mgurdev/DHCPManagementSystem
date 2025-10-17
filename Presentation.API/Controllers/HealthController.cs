using Microsoft.AspNetCore.Mvc;

namespace Presentation.API.Controllers
{
    /// <summary>
    /// Health Check Controller - Sistem sağlık durumunu kontrol eder
    /// Bu endpoint, uygulamanın çalışır durumda olup olmadığını kontrol etmek için kullanılır
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        /// <summary>
        /// Sistem sağlık durumunu döndürür
        /// GET /api/health endpoint'i ile erişilebilir
        /// </summary>
        /// <returns>HTTP 200 OK ile sistem durumu</returns>
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Status = "Healthy",
                Message = "DHCP Management API is running",
                Timestamp = DateTime.UtcNow,
                Version = "1.0.0"
            });
        }
    }
}
