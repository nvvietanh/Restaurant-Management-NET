using RestaurantManagementApp.Domain.Models.Users.Authentication;

namespace RestaurantManagementApp.Domain.Repositories.Interfaces.Users
{
    public interface IUserAccountRepository : IRepository<UserAccount>
    {
        Task<UserAccount?> GetByUsernameAsync(string username);
        Task<UserAccount?> GetByEmailAsync(string email);
        Task<UserAccount?> GetUserWithRolesAndPermissionsAsync(Guid userId);
        Task<bool> UsernameExistsAsync(string username);
    }
}