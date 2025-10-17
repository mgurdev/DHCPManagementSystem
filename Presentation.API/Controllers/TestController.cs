using Microsoft.AspNetCore.Mvc;
using Domain.ValueObjects;

namespace Presentation.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly ILogger<TestController> _logger;

        public TestController(ILogger<TestController> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// Test endpoint - başarılı yanıt döner
        /// </summary>
        /// <returns>Test mesajı</returns>
        [HttpGet("success")]
        public IActionResult GetSuccess()
        {
            _logger.LogInformation("Test success endpoint çağrıldı");
            return Ok(new { Message = "Test başarılı!", Timestamp = DateTime.UtcNow });
        }

        /// <summary>
        /// Test endpoint - ArgumentException fırlatır
        /// </summary>
        /// <param name="invalidParam">Geçersiz parametre</param>
        /// <returns>Exception</returns>
        [HttpGet("argument-exception")]
        public IActionResult GetArgumentException(string invalidParam)
        {
            _logger.LogWarning("ArgumentException test endpoint çağrıldı");
            throw new ArgumentException("Bu bir test ArgumentException'ıdır", nameof(invalidParam));
        }

        /// <summary>
        /// Test endpoint - ValueObject exception fırlatır
        /// </summary>
        /// <param name="invalidIp">Geçersiz IP adresi</param>
        /// <returns>ValueObject exception</returns>
        [HttpGet("valueobject-exception")]
        public IActionResult GetValueObjectException(string invalidIp)
        {
            _logger.LogWarning("ValueObject exception test endpoint çağrıldı");
            
            try
            {
                // Geçersiz IP ile ValueObject oluşturmaya çalış
                var ip = IPAddress.Create(invalidIp);
                return Ok(new { Message = "IP oluşturuldu", IP = ip.Value });
            }
            catch (ArgumentException ex)
            {
                // ValueObject exception'ını yeniden fırlat
                throw new ArgumentException($"IP adresi geçersiz: {invalidIp}. {ex.Message}", nameof(invalidIp), ex);
            }
        }

        /// <summary>
        /// Test endpoint - NotImplementedException fırlatır
        /// </summary>
        /// <returns>NotImplementedException</returns>
        [HttpGet("not-implemented")]
        public IActionResult GetNotImplemented()
        {
            _logger.LogWarning("NotImplementedException test endpoint çağrıldı");
            throw new NotImplementedException("Bu özellik henüz geliştirilme aşamasında");
        }

        /// <summary>
        /// Test endpoint - genel exception fırlatır
        /// </summary>
        /// <returns>Genel exception</returns>
        [HttpGet("general-exception")]
        public IActionResult GetGeneralException()
        {
            _logger.LogWarning("Genel exception test endpoint çağrıldı");
            throw new InvalidOperationException("Bu bir test genel exception'ıdır");
        }
    }
}
