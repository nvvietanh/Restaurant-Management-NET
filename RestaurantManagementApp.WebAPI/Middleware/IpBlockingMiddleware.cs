using System.Net;

namespace RestaurantManagementApp.WebAPI.Middleware
{
    public class IpBlockingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<IpBlockingMiddleware> _logger;
        private readonly IConfiguration _configuration;
        private readonly HashSet<string> _blockedIps;

        public IpBlockingMiddleware(RequestDelegate next, ILogger<IpBlockingMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;

            // Đọc danh sách IP bị chặn từ configuration
            // Danh sách IP bị chặn có thể được cấu hình trong appsettings.json, database, etc.
            var blockedIpsConfig = _configuration.GetSection("BlockedIPs").Get<string[]>() ?? Array.Empty<string>();
            _blockedIps = new HashSet<string>(blockedIpsConfig);
        }

        /// <summary>
        /// Kiểm tra IP của client và chặn nếu nằm trong danh sách bị chặn.
        /// Nếu không thì chuyển tiếp đến middleware tiếp theo trong pipeline
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var clientIp = Helpers.IpAddressHelper.GetClientIpAddress(context);
            
            if (_blockedIps.Contains(clientIp))
            {
                _logger.LogWarning("Blocked request from IP: {ClientIp}", clientIp);
                
                context.Response.StatusCode = (int)HttpStatusCode.Forbidden;
                await context.Response.WriteAsync("Access denied from your IP address.");
                return;
            }

            _logger.LogInformation("Request from IP: {ClientIp} - Allowed", clientIp);
            await _next(context);
        }

        // Use IpAddressHelper.GetClientIpAddress
    }

    // Extension method để dễ dàng register middleware
    public static class IpBlockingMiddlewareExtensions
    {
        public static IApplicationBuilder UseIpBlocking(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<IpBlockingMiddleware>();
        }
    }
}