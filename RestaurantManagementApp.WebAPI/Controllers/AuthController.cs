using Microsoft.AspNetCore.Mvc;
using RestaurantManagementApp.Application.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Asp.Versioning;
using RestaurantManagementApp.Application.Services.Interfaces.Auths;

namespace RestaurantManagementApp.WebAPI.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        /// <summary>
        /// Xác thực người dùng bằng tên đăng nhập và mật khẩu.
        /// Trả về access token và refresh token khi thành công
        /// </summary>
        /// <param name="dto">Thông tin đăng nhập: Username và Password</param>
        /// <returns>AuthResultDto chứa AccessToken, RefreshToken và ExpiresAtUtc</returns>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto dto)
        {
            try
            {
                var result = await _auth.AuthenticateAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized("Invalid username or password");
            }
        }

        /// <summary>
        /// Đổi một refresh token hợp lệ để lấy access token mới
        /// 
        /// </summary>
        /// <param name="dto">RefreshRequestDto chứa refresh token.</param>
        /// <returns>AuthResultDto với AccessToken mới và RefreshToken (nếu hợp lệ).</returns>
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto dto)
        {
            try
            {
                var result = await _auth.RefreshAsync(dto);
                return Ok(result);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized();
            }
        }

        /// <summary>
        /// Endpoint demo người dùng đã xác thực.
        /// Yêu cầu Bearer token hợp lệ.
        /// </summary>
        /// <returns>Identifier của subject và bộ claims.</returns>
        [HttpGet("me")]
        public IActionResult Me()
        {
            if (!(User?.Identity?.IsAuthenticated ?? false))
                return Unauthorized();

            var sub = User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
                        ?? User?.Identity?.Name
                        ?? string.Empty;

            var claims = User?.Claims.Select(c => new { c.Type, c.Value }) ?? Enumerable.Empty<object>();
            return Ok(new { Subject = sub, Claims = claims });
        }
    }
}
