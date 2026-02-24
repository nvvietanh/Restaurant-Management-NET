using RestaurantManagementApp.Application.DTOs;
using RestaurantManagementApp.Application.Services.Interfaces.Auths;
// using RestaurantManagementApp.Domain.Models.Authentication;
// using RestaurantManagementApp.Domain.Repositories.Interfaces.Authentication;
// using RestaurantManagementApp.Domain.Repositories.Interfaces.Users;
// using RestaurantManagementApp.Infrastructure.Security.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Cryptography;
using RestaurantManagementApp.Domain.Models.Users.Authentication;
using RestaurantManagementApp.Domain.Models.Users.Rbac;

namespace RestaurantManagementApp.Application.Services.Implementations.Auths
{

    public class AuthService : IAuthService
    {
        private readonly Domain.Repositories.Interfaces.Users.IUserAccountRepository _userRepo;
        private readonly IJwtService _jwtService;
        private readonly Domain.Repositories.Interfaces.IRepository<RefreshToken> _refreshTokenRepo;
        private readonly Domain.Repositories.Interfaces.IRepository<AccessToken> _accessTokenRepo;
        private readonly Domain.Repositories.Interfaces.IUnitOfWork _uow;

        public AuthService(
            Domain.Repositories.Interfaces.Users.IUserAccountRepository userRepo,
            IJwtService jwtService,
            Domain.Repositories.Interfaces.IRepository<RefreshToken> refreshTokenRepo,
            Domain.Repositories.Interfaces.IRepository<AccessToken> accessTokenRepo,
            Domain.Repositories.Interfaces.IUnitOfWork uow)
        {
            _userRepo = userRepo;
            _jwtService = jwtService;
            _refreshTokenRepo = refreshTokenRepo;
            _accessTokenRepo = accessTokenRepo;
            _uow = uow;
        }

        public async Task<AuthResultDto> AuthenticateAsync(LoginRequestDto request)
        {
            var user = await _userRepo.GetByUsernameAsync(request.Username);
            if (user == null) throw new UnauthorizedAccessException("Invalid username or password");

            // verify password using PBKDF2 parameters matching Infrastructure hasher
            using var pbkdf2 = new Rfc2898DeriveBytes(request.Password, user.PasswordSalt, 100_000, HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(user.PasswordHash.Length);
            if (!CryptographicOperations.FixedTimeEquals(computed, user.PasswordHash))
                throw new UnauthorizedAccessException("Invalid username or password");

            // load roles and permissions
            var full = await _userRepo.GetUserWithRolesAndPermissionsAsync(user.Id);
            var roles = full?.UserRoles?.Select(ur => ur.Role?.RoleName ?? string.Empty).Where(r => !string.IsNullOrEmpty(r)) ?? Enumerable.Empty<string>();
            var permissions = Enumerable.Empty<string>();
            if (full != null)
            {
                var perms = full.UserPermissions?.Select(up => up.Permission?.Resource + "." + up.Permission?.Action ?? string.Empty) ?? Enumerable.Empty<string>();
                var rolePerms = full.UserRoles?.SelectMany(ur => ur.Role?.RolePermissions ?? Enumerable.Empty<RolePermission>())
                    .Select(rp => rp.Permission?.Resource + "." + rp.Permission?.Action ?? string.Empty) ?? Enumerable.Empty<string>();
                permissions = perms.Concat(rolePerms).Where(p => !string.IsNullOrEmpty(p)).Distinct();
            }

            var accessToken = _jwtService.GenerateAccessToken(user.Id, user.Username, roles, permissions);
            var (refreshToken, refreshExpiresAt) = _jwtService.GenerateRefreshToken();

            // parse access token expiry
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(accessToken);
            var expClaim = jwt.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
            DateTime expiresAtUtc = DateTime.UtcNow;
            if (long.TryParse(expClaim, out var expSeconds))
            {
                expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime;
            }

            // Persist refresh token and access token records
            var rtEntity = new RefreshToken
            {
                TokenHash = _jwtService.GetTokenHash(refreshToken),
                ExpiresAt = refreshExpiresAt,
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = null,
                UserAccountId = user.Id
            };
            await _refreshTokenRepo.AddAsync(rtEntity);

            var jti = jwt.Claims.FirstOrDefault(c => c.Type == System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti)?.Value ?? Guid.NewGuid().ToString();
            var atEntity = new AccessToken
            {
                Jti = jti,
                TokenHash = _jwtService.GetTokenHash(accessToken),
                ExpiresAt = expiresAtUtc,
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = null,
                UserAccountId = user.Id,
                RefreshTokenId = rtEntity.Id
            };
            await _accessTokenRepo.AddAsync(atEntity);

            await _uow.SaveChangesAsync();

            return new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAtUtc = expiresAtUtc
            };
        }

        public async Task<AuthResultDto> RefreshAsync(RefreshRequestDto request)
        {
            var hash = _jwtService.GetTokenHash(request.RefreshToken);

            var existing = await _refreshTokenRepo.FirstOrDefaultAsync(r => r.TokenHash == hash);
            if (existing == null) throw new UnauthorizedAccessException("Invalid refresh token");

            // reuse detection
            if (existing.IsRevoked)
            {
                // token was already revoked — possible reuse attack. Revoke all tokens for user as precaution.
                await LogoutAllDevicesAsync(existing.UserAccountId);
                throw new UnauthorizedAccessException("Refresh token has been revoked");
            }

            if (existing.IsExpired) throw new UnauthorizedAccessException("Refresh token expired");

            // rotate: revoke old token and create a new one
            var (newRefreshToken, newRefreshExpiresAt) = _jwtService.GenerateRefreshToken();
            var newHash = _jwtService.GetTokenHash(newRefreshToken);

            existing.RevokedAt = DateTime.UtcNow;
            existing.RevokedByIp = null;
            existing.RevokedReason = "rotated";
            existing.ReplacedByTokenHash = newHash;

            var newRtEntity = new RefreshToken
            {
                TokenHash = newHash,
                ExpiresAt = newRefreshExpiresAt,
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = null,
                UserAccountId = existing.UserAccountId
            };

            await _refreshTokenRepo.AddAsync(newRtEntity);

            // generate new access token for the user
            var full = await _userRepo.GetUserWithRolesAndPermissionsAsync(existing.UserAccountId);
            if (full == null) throw new UnauthorizedAccessException("User not found");

            var roles = full.UserRoles?.Select(ur => ur.Role?.RoleName ?? string.Empty).Where(r => !string.IsNullOrEmpty(r)) ?? Enumerable.Empty<string>();
            var perms = full.UserPermissions?.Select(up => up.Permission?.Resource + "." + up.Permission?.Action ?? string.Empty) ?? Enumerable.Empty<string>();
            var rolePerms = full.UserRoles?.SelectMany(ur => ur.Role?.RolePermissions ?? Enumerable.Empty<RolePermission>())
                .Select(rp => rp.Permission?.Resource + "." + rp.Permission?.Action ?? string.Empty) ?? Enumerable.Empty<string>();
            var permissions = perms.Concat(rolePerms).Where(p => !string.IsNullOrEmpty(p)).Distinct();

            var accessToken = _jwtService.GenerateAccessToken(full.Id, full.Username, roles, permissions);

            // parse access token expiry
            var handler = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler();
            var jwt = handler.ReadJwtToken(accessToken);
            var expClaim = jwt.Claims.FirstOrDefault(c => c.Type == "exp")?.Value;
            DateTime expiresAtUtc = DateTime.UtcNow;
            if (long.TryParse(expClaim, out var expSeconds))
            {
                expiresAtUtc = DateTimeOffset.FromUnixTimeSeconds(expSeconds).UtcDateTime;
            }

            var atEntity = new AccessToken
            {
                Jti = jwt.Claims.FirstOrDefault(c => c.Type == System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Jti)?.Value ?? Guid.NewGuid().ToString(),
                TokenHash = _jwtService.GetTokenHash(accessToken),
                ExpiresAt = expiresAtUtc,
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = null,
                UserAccountId = full.Id,
                RefreshTokenId = newRtEntity.Id
            };

            await _accessTokenRepo.AddAsync(atEntity);

            await _uow.SaveChangesAsync();

            return new AuthResultDto
            {
                AccessToken = accessToken,
                RefreshToken = newRefreshToken,
                ExpiresAtUtc = expiresAtUtc
            };
        }

        public Task RevokeRefreshTokenAsync(string refreshToken)
        {
            var hash = _jwtService.GetTokenHash(refreshToken);
            return RevokeRefreshTokenByHashAsync(hash, "revoked");
        }

        private async Task RevokeRefreshTokenByHashAsync(string tokenHash, string reason)
        {
            var rt = await _refreshTokenRepo.FirstOrDefaultAsync(r => r.TokenHash == tokenHash);
            if (rt == null) return;
            if (!rt.IsRevoked)
            {
                rt.RevokedAt = DateTime.UtcNow;
                rt.RevokedReason = reason;
                rt.RevokedByIp = null;
                await _refreshTokenRepo.UpdateAsync(rt);
                await _uow.SaveChangesAsync();
            }
        }

        public Task LogoutAsync(string refreshToken)
        {
            return LogoutInternalAsync(refreshToken);
        }

        private async Task LogoutInternalAsync(string refreshToken)
        {
            var hash = _jwtService.GetTokenHash(refreshToken);
            var rt = await _refreshTokenRepo.FirstOrDefaultAsync(r => r.TokenHash == hash);
            if (rt == null) return;

            // revoke refresh token
            rt.RevokedAt = DateTime.UtcNow;
            rt.RevokedReason = "logout";
            rt.RevokedByIp = null;
            await _refreshTokenRepo.UpdateAsync(rt);

            // revoke related access tokens
            var ats = await _accessTokenRepo.FindAsync(a => a.RefreshTokenId == rt.Id);
            foreach (var a in ats)
            {
                if (!a.IsRevoked)
                {
                    a.RevokedAt = DateTime.UtcNow;
                    a.RevokedReason = "logout";
                    a.RevokedByIp = null;
                    await _accessTokenRepo.UpdateAsync(a);
                }
            }

            await _uow.SaveChangesAsync();
        }

        public Task LogoutAllDevicesAsync(Guid userId)
        {
            return LogoutAllDevicesInternalAsync(userId);
        }

        private async Task LogoutAllDevicesInternalAsync(Guid userId)
        {
            var rts = await _refreshTokenRepo.FindAsync(r => r.UserAccountId == userId && !r.IsRevoked);
            foreach (var rt in rts)
            {
                rt.RevokedAt = DateTime.UtcNow;
                rt.RevokedReason = "logout_all";
                rt.RevokedByIp = null;
                await _refreshTokenRepo.UpdateAsync(rt);
            }

            var ats = await _accessTokenRepo.FindAsync(a => a.UserAccountId == userId && !a.IsRevoked);
            foreach (var a in ats)
            {
                a.RevokedAt = DateTime.UtcNow;
                a.RevokedReason = "logout_all";
                a.RevokedByIp = null;
                await _accessTokenRepo.UpdateAsync(a);
            }

            await _uow.SaveChangesAsync();
        }

        public Task RevokeTokensOnPasswordChangeAsync(Guid userId)
        {
            return RevokeTokensOnPasswordChangeInternalAsync(userId);
        }

        private async Task RevokeTokensOnPasswordChangeInternalAsync(Guid userId)
        {
            var rts = await _refreshTokenRepo.FindAsync(r => r.UserAccountId == userId && !r.IsRevoked);
            foreach (var rt in rts)
            {
                rt.RevokedAt = DateTime.UtcNow;
                rt.RevokedReason = "password_change";
                rt.RevokedByIp = null;
                await _refreshTokenRepo.UpdateAsync(rt);
            }

            var ats = await _accessTokenRepo.FindAsync(a => a.UserAccountId == userId && !a.IsRevoked);
            foreach (var a in ats)
            {
                a.RevokedAt = DateTime.UtcNow;
                a.RevokedReason = "password_change";
                a.RevokedByIp = null;
                await _accessTokenRepo.UpdateAsync(a);
            }

            await _uow.SaveChangesAsync();
        }

        public Task<bool> IsAccessTokenValidAsync(string jti)
        {
            return IsAccessTokenValidInternalAsync(jti);
        }

        private async Task<bool> IsAccessTokenValidInternalAsync(string jti)
        {
            var at = await _accessTokenRepo.FirstOrDefaultAsync(a => a.Jti == jti);
            if (at == null) return false;
            return at.IsActive;
        }
    }
}