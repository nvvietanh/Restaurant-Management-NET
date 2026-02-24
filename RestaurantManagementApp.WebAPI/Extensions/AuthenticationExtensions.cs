using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using RestaurantManagementApp.WebAPI.Configuration;

namespace RestaurantManagementApp.WebAPI.Extensions
{
    /// <summary>
    /// Extension methods để cấu hình JWT Authentication
    /// </summary>
    public static class AuthenticationExtensions
    {
        /// <summary>
        /// Cấu hình JWT Bearer Authentication với custom events và validation parameters
        /// </summary>
        /// <param name="services">Service collection</param>
        /// <param name="configuration">Configuration để đọc JWT settings</param>
        /// <returns>Service collection để method chaining</returns>
        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            // Bind JWT configuration từ appsettings.json
            var jwtConfig = new JwtConfiguration();
            configuration.GetSection(JwtConfiguration.SectionName).Bind(jwtConfig);
            
            if (string.IsNullOrEmpty(jwtConfig.Secret))
                throw new InvalidOperationException("JWT Secret không được cấu hình trong appsettings.json");

            // Register JwtConfiguration instance để inject vào services khác
            services.Configure<JwtConfiguration>(configuration.GetSection(JwtConfiguration.SectionName));

            var key = Encoding.ASCII.GetBytes(jwtConfig.Secret);

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.RequireHttpsMetadata = jwtConfig.RequireHttpsMetadata;
                    options.SaveToken = jwtConfig.SaveToken;

                    // Cấu hình events để xử lý authentication lifecycle
                    options.Events = new JwtBearerEvents
                    {
                        OnChallenge = context =>
                        {
                            // Custom 401 response format
                            context.HandleResponse();
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            context.Response.ContentType = "application/json";
                            return context.Response.WriteAsync("{\"error\": \"Unauthorized - Invalid or Missing Token\"}");
                        },
                        OnTokenValidated = context =>
                        {
                            // Log successful token validation
                            var logger = context.HttpContext.RequestServices.GetService<ILogger<Program>>();
                            logger?.LogInformation("JWT token validated successfully for user: {User}",
                                context.Principal?.Identity?.Name ?? "Unknown");
                            return Task.CompletedTask;
                        },
                        OnAuthenticationFailed = context =>
                        {
                            // Log authentication failures với chi tiết phù hợp
                            var logger = context.HttpContext.RequestServices.GetService<ILogger<Program>>();
                            
                            if (context.Exception is SecurityTokenExpiredException)
                            {
                                logger?.LogInformation(context.Exception, "JWT token expired");
                            }
                            else if (context.Exception is SecurityTokenException)
                            {
                                logger?.LogInformation(context.Exception, "JWT token validation failed");
                            }
                            else
                            {
                                logger?.LogError(context.Exception, "Unexpected JWT authentication error");
                            }
                            
                            return Task.CompletedTask;
                        }
                    };

                    // Token validation parameters
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(key),
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidIssuer = jwtConfig.Issuer,
                        ValidAudience = jwtConfig.Audience,
                        ClockSkew = jwtConfig.ClockSkew
                    };
                });

            return services;
        }
    }
}