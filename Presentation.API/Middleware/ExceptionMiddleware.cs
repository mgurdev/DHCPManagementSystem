using System.Net;
using System.Text.Json;
using Serilog;

namespace Presentation.API.Middleware
{
    /// <summary>
    /// Global Exception Handling Middleware
    /// Tüm uygulama genelinde exception'ları yakalar, loglar ve kullanıcı dostu yanıtlar döner.
    /// CorrelationId ile request'leri takip eder ve sensitive data'yı maskeler.
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        /// <summary>
        /// ExceptionMiddleware constructor
        /// </summary>
        /// <param name="next">Sonraki middleware</param>
        /// <param name="logger">Logger instance</param>
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Middleware pipeline'ında çalışan ana metod
        /// </summary>
        /// <param name="context">HTTP context</param>
        /// <returns>Task</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // CorrelationId'yi request header'ından al veya oluştur
                var correlationId = GetOrCreateCorrelationId(context);
                
                // CorrelationId'yi response header'ına ekle
                context.Response.Headers["X-Correlation-ID"] = correlationId;
                
                // Sonraki middleware'e geç
                await _next(context);
            }
            catch (Exception ex)
            {
                // Exception'ı logla ve kullanıcı dostu yanıt döndür
                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Exception'ı yakalar, loglar ve kullanıcı dostu yanıt döner
        /// </summary>
        /// <param name="context">HTTP context</param>
        /// <param name="exception">Yakalanan exception</param>
        /// <returns>Task</returns>
        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var correlationId = GetOrCreateCorrelationId(context);
            
            // Exception tipine göre HTTP status code belirle
            var (statusCode, message) = GetExceptionDetails(exception);
            
            // Response'u hazırla
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;
            
            // Kullanıcı dostu yanıt oluştur
            var response = new
            {
                Error = "Bir hata oluştu",
                Message = message,
                CorrelationId = correlationId,
                Timestamp = DateTime.UtcNow,
                StatusCode = (int)statusCode
            };

            // Exception'ı detaylı logla (sensitive data maskelenmiş)
            LogException(exception, correlationId, context);

            // JSON yanıtını döndür
            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }

        /// <summary>
        /// Exception tipine göre HTTP status code ve kullanıcı mesajı belirler
        /// </summary>
        /// <param name="exception">Exception</param>
        /// <returns>HTTP status code ve mesaj</returns>
        private static (HttpStatusCode statusCode, string message) GetExceptionDetails(Exception exception)
        {
            return exception switch
            {
                ArgumentNullException => (HttpStatusCode.BadRequest, "Gerekli parametre eksik: " + exception.Message),
                ArgumentException => (HttpStatusCode.BadRequest, "Geçersiz parametre: " + exception.Message),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Bu işlem için yetkiniz bulunmuyor"),
                NotImplementedException => (HttpStatusCode.NotImplemented, "Bu özellik henüz geliştirilme aşamasında"),
                TimeoutException => (HttpStatusCode.RequestTimeout, "İşlem zaman aşımına uğradı, lütfen tekrar deneyin"),
                _ => (HttpStatusCode.InternalServerError, "Beklenmeyen bir hata oluştu, lütfen daha sonra tekrar deneyin")
            };
        }

        /// <summary>
        /// Exception'ı detaylı loglar (sensitive data maskelenmiş)
        /// </summary>
        /// <param name="exception">Exception</param>
        /// <param name="correlationId">Correlation ID</param>
        /// <param name="context">HTTP context</param>
        private void LogException(Exception exception, string correlationId, HttpContext context)
        {
            // Sensitive data'yı maskeler
            var maskedHeaders = MaskSensitiveData(context.Request.Headers);
            var maskedQuery = MaskSensitiveData(context.Request.QueryString.ToString());

            _logger.LogError(exception, 
                "Exception yakalandı - CorrelationId: {CorrelationId}, " +
                "Method: {Method}, Path: {Path}, " +
                "Headers: {Headers}, Query: {Query}, " +
                "UserAgent: {UserAgent}, RemoteIP: {RemoteIP}",
                correlationId,
                context.Request.Method,
                context.Request.Path,
                maskedHeaders,
                maskedQuery,
                context.Request.Headers.UserAgent.ToString(),
                context.Connection.RemoteIpAddress?.ToString());
        }

        /// <summary>
        /// Sensitive data'yı maskeler (password, token, key vb.)
        /// </summary>
        /// <param name="data">Maskelenecek data</param>
        /// <returns>Maskelenmiş data</returns>
        private static string MaskSensitiveData(string data)
        {
            if (string.IsNullOrEmpty(data)) return data;

            var sensitiveKeys = new[] { "password", "token", "key", "secret", "authorization", "bearer" };
            
            foreach (var key in sensitiveKeys)
            {
                // Case-insensitive replacement
                data = System.Text.RegularExpressions.Regex.Replace(
                    data, 
                    $@"{key}\s*[:=]\s*[^\s,}}]+", 
                    $"{key}=***MASKED***", 
                    System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }
            
            return data;
        }

        /// <summary>
        /// Sensitive data'yı header'larda maskeler
        /// </summary>
        /// <param name="headers">HTTP headers</param>
        /// <returns>Maskelenmiş headers</returns>
        private static string MaskSensitiveData(IHeaderDictionary headers)
        {
            var headerDict = new Dictionary<string, string>();
            
            foreach (var header in headers)
            {
                var key = header.Key.ToLower();
                var value = key.Contains("authorization") || key.Contains("token") || key.Contains("key") 
                    ? "***MASKED***" 
                    : header.Value.ToString();
                    
                headerDict[header.Key] = value;
            }
            
            return JsonSerializer.Serialize(headerDict);
        }

        /// <summary>
        /// CorrelationId'yi request header'ından al veya yeni oluştur
        /// </summary>
        /// <param name="context">HTTP context</param>
        /// <returns>CorrelationId</returns>
        private static string GetOrCreateCorrelationId(HttpContext context)
        {
            // Request header'ından CorrelationId al
            if (context.Request.Headers.TryGetValue("X-Correlation-ID", out var correlationId))
            {
                return correlationId.ToString();
            }

            // Yoksa yeni oluştur
            return Guid.NewGuid().ToString();
        }
    }
}
