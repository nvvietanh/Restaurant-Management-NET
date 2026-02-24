using System.Collections.Concurrent;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace RestaurantManagementApp.WebAPI.Middleware
{
    public class DuplicateRequestPreventionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<DuplicateRequestPreventionMiddleware> _logger;
        private readonly IConfiguration _configuration;
        
        // Cache để lưu trữ request fingerprints
        private static readonly ConcurrentDictionary<string, RequestInfo> _requestCache = new();
        private readonly TimeSpan _duplicateWindow;
        private readonly HashSet<string> _protectedPaths;

        public DuplicateRequestPreventionMiddleware(RequestDelegate next, ILogger<DuplicateRequestPreventionMiddleware> logger, IConfiguration configuration)
        {
            _next = next;
            _logger = logger;
            _configuration = configuration;

            // Thời gian window để kiểm tra duplicate (default: 60 giây)
            var windowSeconds = _configuration.GetValue<int>("DuplicateRequestWindow", 60);
            _duplicateWindow = TimeSpan.FromSeconds(windowSeconds);

            // Danh sách các đường dẫn cần bảo vệ khỏi duplicate requests
            var protectedPathsConfig = _configuration.GetSection("DuplicateProtectedPaths").Get<string[]>() ?? Array.Empty<string>();
            _protectedPaths = new HashSet<string>(protectedPathsConfig, StringComparer.OrdinalIgnoreCase);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower() ?? "";
            
            // Chỉ kiểm tra duplicate cho các đường dẫn được bảo vệ (eg. payment, order, etc.) và HTTP methods có side effects (eg. các method POST, PUT, DELETE)
            if (!ShouldCheckForDuplicate(context, path))
            {
                await _next(context);
                return;
            }

            // Tạo fingerprint cho request
            var requestFingerprint = await CreateRequestFingerprint(context);
            
            // Kiểm tra duplicate
            if (IsDuplicateRequest(requestFingerprint))
            {
                _logger.LogWarning("Duplicate request detected: {Path} with fingerprint: {Fingerprint}", 
                    context.Request.Path, requestFingerprint);
                
                await ReturnDuplicateRequestResponse(context);
                return;
            }

            // Lưu request fingerprint
            StoreRequestFingerprint(requestFingerprint);
            
            try
            {
                await _next(context);
            }
            finally
            {
                // Cleanup expired entries periodically
                CleanupExpiredEntries();
            }
        }

        private bool ShouldCheckForDuplicate(HttpContext context, string path)
        {
            // Chỉ kiểm tra cho POST, PUT, PATCH, DELETE
            var method = context.Request.Method.ToUpper();
            if (method == "GET" || method == "HEAD" || method == "OPTIONS")
            {
                return false;
            }

            // Kiểm tra xem path có trong danh sách protected không
            return _protectedPaths.Any(protectedPath => path.StartsWith(protectedPath.ToLower()));
        }

        /// <summary>
        /// tạo fingerprint duy nhất cho request dựa trên method, path, query params, body, IP, API key/user id
        /// Định dạng: METHOD|PATH|query1=val1&amp;query2=val2|IP:client_ip|ApiKey:api_key|Body:request_body
        /// Eg: POST|/api/payment|a=1&amp;b=2|IP:203.0.113.5|Body:{"amount":100000,"currency":"VND"}
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        private async Task<string> CreateRequestFingerprint(HttpContext context)
        {
            var fingerprintBuilder = new StringBuilder();
            
            // Thêm method và path
            fingerprintBuilder.Append(context.Request.Method);
            fingerprintBuilder.Append("|");
            fingerprintBuilder.Append(context.Request.Path);

            // Thêm query parameters (sorted để consistent)
            // eg. ?b=2&a=1 và ?a=1&b=2 sẽ tạo cùng fingerprint
            if (context.Request.Query.Any())
            {
                fingerprintBuilder.Append("|");
                var sortedQuery = context.Request.Query.OrderBy(q => q.Key);
                foreach (var query in sortedQuery)
                {
                    fingerprintBuilder.Append($"{query.Key}={query.Value}");
                }
            }
            
            // Thêm client IP
            var clientIp = Helpers.IpAddressHelper.GetClientIpAddress(context);
            fingerprintBuilder.Append("|IP:");
            fingerprintBuilder.Append(clientIp);
            
            // Thêm API Key hoặc User ID nếu có
            if (context.Items.ContainsKey("ApiKey"))
            {
                fingerprintBuilder.Append("|ApiKey:");
                fingerprintBuilder.Append(context.Items["ApiKey"]);
            }
            
            // Thêm request body cho POST/PUT requests nếu nhỏ hơn 1MB
            if (context.Request.ContentLength > 0 && context.Request.ContentLength < 1024 * 1024) // Chỉ với body < 1MB
            {
                context.Request.EnableBuffering();
                using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, leaveOpen: true);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0; // Reset position để middleware khác có thể đọc
                
                if (!string.IsNullOrEmpty(body))
                {
                    fingerprintBuilder.Append("|Body:");
                    fingerprintBuilder.Append(body);
                }
            }

            // Tạo hash MD5 từ fingerprint // hash 1 chiều để cần che dấu nội dung nhạy cảm như body, api key
            // MD5 vs SHA256: MD5 nhanh hơn, ít memory hơn, đủ dùng cho fingerprinting với bài toán nhận diện duplicate requests trong thời gian ngắn. SHA256 ít collision hơn (không gian mã lớn hơn), nhưng tốn memory và có độ phức tạp tính toán hơn, nên khi cần bảo mật cao hơn thì mới dùng
            using var md5 = MD5.Create(); // dùng using để tự dispose sau khi ra khỏi scope
            var fingerprintBytes = Encoding.UTF8.GetBytes(fingerprintBuilder.ToString());
            var hashBytes = md5.ComputeHash(fingerprintBytes);
            return Convert.ToHexString(hashBytes);
        }

        // Use IpAddressHelper.GetClientIpAddress

        private bool IsDuplicateRequest(string fingerprint)
        {
            if (_requestCache.TryGetValue(fingerprint, out var existingRequest))
            {
                return DateTime.UtcNow - existingRequest.Timestamp < _duplicateWindow;
            }
            return false;
        }

        private void StoreRequestFingerprint(string fingerprint)
        {
            _requestCache.TryAdd(fingerprint, new RequestInfo
            {
                Timestamp = DateTime.UtcNow,
                Fingerprint = fingerprint
            });
        }

        private void CleanupExpiredEntries()
        {
            // Chỉ cleanup mỗi 1000 requests để tránh ảnh hưởng performance
            if (Random.Shared.Next(1000) == 0)
            {
                var cutoffTime = DateTime.UtcNow - _duplicateWindow;
                var expiredKeys = _requestCache
                    .Where(kvp => kvp.Value.Timestamp < cutoffTime)
                    .Select(kvp => kvp.Key)
                    .ToList();

                foreach (var key in expiredKeys)
                {
                    _requestCache.TryRemove(key, out _);
                }

                _logger.LogInformation("Cleaned up {Count} expired request fingerprints", expiredKeys.Count);
            }
        }

        private async Task ReturnDuplicateRequestResponse(HttpContext context)
        {
            context.Response.StatusCode = (int)HttpStatusCode.Conflict;
            context.Response.ContentType = "application/json";
            
            var errorResponse = new
            {
                error = "Duplicate Request",
                message = "This request was already processed recently. Please wait before retrying.",
                statusCode = 409,
                timestamp = DateTime.UtcNow
            };

            var jsonResponse = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(jsonResponse);
        }
    }

    public class RequestInfo
    {
        public DateTime Timestamp { get; set; }
        public string Fingerprint { get; set; } = string.Empty;
    }

    // Extension method để dễ dàng register middleware
    public static class DuplicateRequestPreventionMiddlewareExtensions
    {
        public static IApplicationBuilder UseDuplicateRequestPrevention(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<DuplicateRequestPreventionMiddleware>();
        }
    }
}