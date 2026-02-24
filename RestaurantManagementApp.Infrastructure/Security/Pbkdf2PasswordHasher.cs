using System;
using System.Security.Cryptography;

namespace RestaurantManagementApp.Infrastructure.Security
{
    /// <summary>
    /// PBKDF2 password hasher (HMAC-SHA256).
    /// Đặc điểm: 
    /// - băm với độ dài cố định
	/// - lưu trữ salt riêng
    /// </summary>
    public class Pbkdf2PasswordHasher : IPasswordHasher
    {
        private readonly int _iterations;
        private readonly int _saltSize;
        private readonly int _hashSize;

        public Pbkdf2PasswordHasher(int iterations = 100_000, int saltSize = 16, int hashSize = 32)
        {
			// - iterations: số vòng lặp băm, càng nhiều càng khó brute-force
			// - saltSize: độ dài salt, càng dài càng tránh được rainbow table. rainbow table là bảng băm trước tính toán sẵn để tra cứu nhanh. hacker có thể dùng bảng này để dò tìm mật khẩu từ hash nếu salt quá ngắn hoặc không có salt
			// - hashSize: độ dài hash, càng dài càng khó bị collision giữa các mật khẩu khác nhau
            _iterations = iterations;
            _saltSize = saltSize;
            _hashSize = hashSize;
        }

        public (byte[] hash, byte[] salt) HashPassword(string password)
        {
            if (password == null) throw new ArgumentNullException(nameof(password));

            var salt = new byte[_saltSize];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, _iterations, HashAlgorithmName.SHA256);
            var hash = pbkdf2.GetBytes(_hashSize);
            return (hash, salt);
        }

        public bool VerifyHashedPassword(byte[] storedHash, byte[] storedSalt, string providedPassword)
        {
            if (storedHash == null || storedSalt == null) return false;
            if (providedPassword == null) return false;

			// Tạo lại hash từ mật khẩu nhập vào và salt đã lưu
			using var pbkdf2 = new Rfc2898DeriveBytes(providedPassword, storedSalt, _iterations, HashAlgorithmName.SHA256);
            var computed = pbkdf2.GetBytes(_hashSize);

			// sử dụng so sánh thời gian cố định để tránh tấn công timing
			// Nếu dùng toán tử == để so sánh hai mảng byte, thời gian thực thi sẽ phụ thuộc vào độ giống nhau của từng phần tử -> hacker có thể đo thời gian để suy ra thông tin về hash
			// FixedTimeEquals đảm bảo rằng thời gian so sánh luôn như nhau, bất kể nội dung mảng, giúp ngăn chặn việc rò rỉ thông tin qua thời gian phản hồi.
            return CryptographicOperations.FixedTimeEquals(computed, storedHash);
        }
    }
}
