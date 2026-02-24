namespace RestaurantManagementApp.Infrastructure.Auth
{
    public class JwtOptions
    {
        public string Issuer { get; set; } = "RMA";
        public string Audience { get; set; } = "RMAUsers";
        public string Secret { get; set; } = null!; // symmetric key
        public int AccessTokenMinutes { get; set; } = 15;
        public int RefreshTokenDays { get; set; } = 30;
    }
}
