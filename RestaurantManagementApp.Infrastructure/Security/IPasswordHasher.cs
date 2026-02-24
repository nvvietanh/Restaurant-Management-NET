using System;

namespace RestaurantManagementApp.Infrastructure.Security
{
    public interface IPasswordHasher
    {
        // Băm mật khẩu với salt
        (byte[] hash, byte[] salt) HashPassword(string password);

        // So sánh mật khẩu đã băm với mật khẩu nhập vào
        bool VerifyHashedPassword(byte[] storedHash, byte[] storedSalt, string providedPassword);
    }
}
