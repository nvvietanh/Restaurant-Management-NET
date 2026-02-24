namespace RestaurantManagementApp.Application.DTOs
{
    public class AuthResultDto
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
