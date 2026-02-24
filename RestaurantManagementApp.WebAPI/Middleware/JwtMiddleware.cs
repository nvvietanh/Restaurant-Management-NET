using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.Linq;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace RestaurantManagementApp.WebAPI.Middleware
{
    /// <summary>
    /// Middleware để kiểm tra JWT token trong header của request
    /// Note: Hiện không sử dụng middleware này. JWT được cấu hình trong **.WebAPI.Extensions.AuthenticationExtensions.AddJwtAuthentication
    /// </summary>
    public class JwtMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly string? _secret;
        private readonly string? _issuer;
        private readonly string? _audience;

        // clockSkew cho phép một khoảng thời gian "lệch" nhỏ khi kiểm tra thời gian hết hạn của token. 
        // cho phép token vẫn được chấp nhận trong khoảng _clockSkew sau thời điểm exp,
        // tránh các vấn đề về đồng bộ thời gian giữa các hệ thống. 
        private readonly TimeSpan _clockSkew;
        private readonly ILogger<JwtMiddleware> _logger;

        public JwtMiddleware(RequestDelegate next, IConfiguration configuration, ILogger<JwtMiddleware> logger)
        {
            _next = next;
            _secret = configuration["Jwt:Secret"];
            _issuer = configuration["Jwt:Issuer"];
            _audience = configuration["Jwt:Audience"];
            _logger = logger;

            // parse clock skew if present, default to 0:05
            if (TimeSpan.TryParse(configuration["Jwt:ClockSkew"], out var cs)) _clockSkew = cs;
            else _clockSkew = TimeSpan.FromSeconds(5);
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(' ').Last();
            if (token != null)
            {
                if (!AttachUserToContext(context, token))
                {
                    // Q: vì sao không ném ra UnauthorizedAccessException (để ExceptionHandlingMiddleware bắt) mà trả về 401 trực tiếp?
                    // A: ExceptionHandlingMiddleware ghi log lỗi, và thường chỉ bắt các lỗi bất thường không mong muốn (như bug trong code) của hệ thống. Xác thực thất bại (401) không phải lỗi bất thường của hệ thống, mà là nhiệm vụ của authen, do đó, Authen middleware tự trả về 401.

                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    context.Response.ContentType = "application/json";
                    await context.Response.WriteAsync("{ \"error\": \"Unauthorized - Invalid or missing token\" }");
                    return;
                }
            }
            else
            {
                // Không có token: tạo anonymous user để UseAuthorization có thể xử lý [Authorize] attributes
                context.User = new ClaimsPrincipal(new ClaimsIdentity());
            }

            await _next(context);
        }

        private bool AttachUserToContext(HttpContext context, string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            if (string.IsNullOrEmpty(_secret))
            {
                _logger?.LogError("JwtMiddleware: Jwt:Secret is not configured. Token validation cannot proceed.");
                return false;
            }

            var key = Encoding.ASCII.GetBytes(_secret);
            try
            {
                var tvp = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = true,
                    ValidIssuer = _issuer,
                    ValidateAudience = true,
                    ValidAudience = _audience,
                    ValidateLifetime = true,
                    ClockSkew = _clockSkew
                };

                var claimsPrincipal = tokenHandler.ValidateToken(token, tvp, out _);

                // Đảm bảo ClaimsIdentity có authentication scheme để UseAuthorization nhận diện
                var identity = claimsPrincipal.Identity as ClaimsIdentity;
                if (identity != null && string.IsNullOrEmpty(identity.AuthenticationType))
                {
                    // Tạo identity mới với authentication scheme
                    var authenticatedIdentity = new ClaimsIdentity(identity.Claims, JwtBearerDefaults.AuthenticationScheme);
                    context.User = new ClaimsPrincipal(authenticatedIdentity);
                }
                else
                {
                    context.User = claimsPrincipal;
                }

                return true;
            }
            catch (SecurityTokenExpiredException ex)
            {
                _logger?.LogInformation(ex, "JwtMiddleware: token expired");
                return false;
            }
            catch (SecurityTokenException ex)
            {
                _logger?.LogInformation(ex, "JwtMiddleware: token validation failed");
                return false;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "JwtMiddleware: unexpected error while validating token");
                return false;
            }
        }
    }
}
