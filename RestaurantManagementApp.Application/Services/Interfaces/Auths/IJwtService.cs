using System.Security.Claims;
using System.Collections.Generic;

namespace RestaurantManagementApp.Application.Services.Interfaces.Auths
{
    public interface IJwtService
    {
        string GenerateAccessToken(Guid userId, string username, IEnumerable<string> roles, IEnumerable<string> permissions);
        (string token, DateTime expiresAt) GenerateRefreshToken();
        ClaimsPrincipal? ValidateToken(string token, bool validateLifetime = true);
        string GetTokenHash(string token);
    }
}
