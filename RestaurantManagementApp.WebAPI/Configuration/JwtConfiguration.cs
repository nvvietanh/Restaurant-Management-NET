namespace RestaurantManagementApp.WebAPI.Configuration
{
    /// <summary>
    /// Cấu hình JWT Options để bind từ appsettings.json
    /// </summary>
    public class JwtConfiguration
    {
        public const string SectionName = "Jwt";

        /// <summary>
        /// Secret key để ký JWT token
        /// </summary>
        public string Secret { get; set; } = string.Empty;

        /// <summary>
        /// JWT Issuer
        /// </summary>
        public string Issuer { get; set; } = "RMA";

        /// <summary>
        /// JWT Audience
        /// </summary>
        public string Audience { get; set; } = "RMAUsers";

        /// <summary>
        /// Access token lifetime (phút)
        /// </summary>
        public int AccessTokenMinutes { get; set; } = 15;

        /// <summary>
        /// Refresh token lifetime (ngày)
        /// </summary>
        public int RefreshTokenDays { get; set; } = 30;

        /// <summary>
        /// Clock skew tolerance
        /// </summary>
        public TimeSpan ClockSkew { get; set; } = TimeSpan.FromSeconds(5);

        /// <summary>
        /// Có require HTTPS không (production nên true)
        /// </summary>
        public bool RequireHttpsMetadata { get; set; } = false;

        /// <summary>
        /// Có save token vào AuthenticationProperties không
        /// </summary>
        public bool SaveToken { get; set; } = true;
    }
}