using System.Net;
using System.Text.Json;

namespace RestaurantManagementApp.WebAPI.Middleware
{
    /// <summary>
    /// Middleware để kiểm tra các trường API key trong header của request
    /// (hiện chưa áp dụng)
    /// </summary>
    public class ApiKeyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiKeyAuthenticationMiddleware> _logger;
        private readonly IConfiguration _configuration;
        private readonly HashSet<string> _validApiKeys;
        private readonly HashSet<string> _excludedPaths;

        public ApiKeyAuthenticationMiddleware(RequestDelegate next, ILogger<ApiKeyAuthenticationMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;

            // Đọc danh sách API keys hợp lệ - mock từ configuration
            var apiKeysConfig = _configuration.GetSection("ValidApiKeys").Get<string[]>() ?? Array.Empty<string>();
            _validApiKeys = new HashSet<string>(apiKeysConfig);

            // Các đường dẫn không cần kiểm tra API key
            var excludedPathsConfig = _configuration.GetSection("ApiKeyExcludedPaths").Get<string[]>() ??
                new[] { "/swagger", "/health", "/login", "/register" };
            _excludedPaths = new HashSet<string>(excludedPathsConfig, StringComparer.OrdinalIgnoreCase);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";

            // Bỏ qua kiểm tra API key cho các đường dẫn được loại trừ
            if (_excludedPaths.Any(excludedPath => path.StartsWith(excludedPath.ToLower())))
            {
                await _next(context);
                return;
            }

            // Thử lấy API key từ header
            if (!context.Request.Headers.TryGetValue("API-Key", out var apiKeyValues))
            {
                _logger.LogWarning("Request to {Path} without API-Key header", context.Request.Path);
                await RedirectToLogin(context);
                return;
            }

            var apiKey = apiKeyValues.FirstOrDefault();

            // case API key rỗng
            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogWarning("Request to {Path} with empty API-Key", context.Request.Path);
                await RedirectToLogin(context);
                return;
            }

            // case API key không hợp lệ -> redirect về trang login
            if (!IsValidApiKey(apiKey))
            {
                _logger.LogWarning("Request to {Path} with invalid API-Key: {ApiKey}", context.Request.Path, apiKey);
                await RedirectToLogin(context);
                return;
            }

            _logger.LogInformation("Valid API-Key provided for {Path}", context.Request.Path);

            // Thêm thông tin API key vào context để sử dụng sau này
            context.Items["ApiKey"] = apiKey;

            await _next(context);
        }

        private bool IsValidApiKey(string apiKey)
        {
            // Kiểm tra API key
            // TODO: cài đặt logic kiểm tra từ database, cache, service khi app trưởng thành
            if (_validApiKeys.Contains(apiKey))
            {
                return true;
            }

            // TODO: các logic theo nghiệp vụ khi app trưởng thành
            // Eg: kiểm tra format, expiration date, permissions, etc.
            // ....

            return IsValidApiKeyFormat(apiKey);
        }

        private bool IsValidApiKeyFormat(string apiKey)
        {
            // Eg: ít nhất 32 ký tự
            return !string.IsNullOrEmpty(apiKey) && apiKey.Length >= 32;
        }

        /// <summary>
        /// Handle request không có API key hoặc API key không hợp lệ
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        private async Task RedirectToLogin(HttpContext context)
        {
            // Nếu là API request (có header Accept: application/json), trả về 401 + response body
            var acceptHeader = context.Request.Headers["Accept"].ToString();

            if (acceptHeader.Contains("application/json"))
            {
                context.Response.StatusCode = (int)HttpStatusCode.Unauthorized;
                context.Response.ContentType = "application/json";

                var errorResponse = new
                {
                    error = "Unauthorized",
                    message = "Valid API-Key is required. Please include 'API-Key' header with a valid key.",
                    statusCode = 401,
                    timestamp = DateTime.UtcNow
                };

                var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                await context.Response.WriteAsync(jsonResponse);
            }
            else
            {
                // Nếu là browser request, chỉ redirect về trang login
                context.Response.StatusCode = (int)HttpStatusCode.Redirect;
                context.Response.Headers["Location"] = "/login?returnUrl=" + Uri.EscapeDataString(context.Request.Path);
                await context.Response.WriteAsync("Redirecting to login...");
            }
        }
    }

    // Extension method để register middleware
    public static class ApiKeyAuthenticationMiddlewareExtensions
    {
        public static IApplicationBuilder UseApiKeyAuthentication(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ApiKeyAuthenticationMiddleware>();
        }
    }
}