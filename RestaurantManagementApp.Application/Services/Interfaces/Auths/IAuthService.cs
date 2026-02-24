using RestaurantManagementApp.Application.DTOs;

namespace RestaurantManagementApp.Application.Services.Interfaces.Auths
{
    public interface IAuthService
    {
        Task<AuthResultDto> AuthenticateAsync(LoginRequestDto request); // login
        Task<AuthResultDto> RefreshAsync(RefreshRequestDto request);
        Task RevokeRefreshTokenAsync(string refreshToken);
        
        // Enhanced security methods
        Task LogoutAsync(string refreshToken);
        Task LogoutAllDevicesAsync(Guid userId);
        Task RevokeTokensOnPasswordChangeAsync(Guid userId);
        Task<bool> IsAccessTokenValidAsync(string jti);
    }
}
