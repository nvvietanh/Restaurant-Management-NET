using Microsoft.EntityFrameworkCore;
using RestaurantManagementApp.Domain.Repositories.Interfaces.Users;
using RestaurantManagementApp.Domain.Models.Users.Authentication;
using RestaurantManagementApp.Infrastructure.Data;

namespace RestaurantManagementApp.Infrastructure.Repositories.EfRepositories.Users
{
    public class UserAccountRepository : Repository<UserAccount>, IUserAccountRepository
    {
        public UserAccountRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<UserAccount?> GetByUsernameAsync(string username)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<UserAccount?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<UserAccount?> GetUserWithRolesAndPermissionsAsync(Guid userId)
        {
            return await _context.UserAccounts
                .Include(u => u.UserRoles) // includes UserRole
                    .ThenInclude(ur => ur.Role)
                        .ThenInclude(r => r.RolePermissions)
                            .ThenInclude(rp => rp.Permission)
                .Include(u => u.UserPermissions)
                .Include(u => u.RefreshTokens)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }

        public async Task<bool> UsernameExistsAsync(string username)
        {
            return await _dbSet.AnyAsync(u => u.Username == username);
        }
    }
}