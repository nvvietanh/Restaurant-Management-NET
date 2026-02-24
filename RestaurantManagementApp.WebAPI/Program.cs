using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using RestaurantManagementApp.Application.DependencyInjection;
using RestaurantManagementApp.Infrastructure;
using RestaurantManagementApp.Infrastructure.DependencyInjection;
using RestaurantManagementApp.Infrastructure.Auth;
using RestaurantManagementApp.Infrastructure.Data;
using RestaurantManagementApp.WebAPI.Middleware; // custom middleware
using RestaurantManagementApp.WebAPI.Extensions; // custom extensions
using RestaurantManagementApp.WebAPI.Seed; // seeding helper
using Asp.Versioning; // API Versioning
using Asp.Versioning.ApiExplorer; // API Versioning Explorer


namespace RestaurantManagementApp.WebAPI
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args); // return a WebApplicationBuilder instance

            // Add services to the container.
            builder.Services.AddControllers();

            // Configure CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowReactApp", policy =>
                {
                    policy.WithOrigins(
                        "http://localhost:5174",
                        "http://localhost:3000",
                        "http://localhost:5173"
                    )
                        .AllowAnyHeader()       
                        .AllowAnyMethod()
                        .AllowCredentials();
                });

                // For development - allow all origins (less secure)
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()         
                            .AllowAnyHeader()
                            .AllowAnyMethod();
                });
            });

            // Register application and infrastructure layers
            // Register Application first (contracts, handlers), then Infrastructure (concrete implementations)
            builder.Services.AddApplication(builder.Configuration);

            // Infrastructure may depend on Application layer, so register it after
            // Trong InfrastructureServiceCollectionExtensions.AddInfrastructure, có đăng ký AppDbContext, các repository, các impl service
            // Impl của business service  nằm trong Application Layer hoặc Domain Layer thì hợp lý hơn
            // Infrastructure Layer chỉ nên chứa impl của các infrastructure-specific service như: data access (db, in-memory cache, redis cache,...), external services (email, sms,...), v.v.
            builder.Services.AddInfrastructure(builder.Configuration);
            
            // Note: builder.Configuration chỉ lấy các key-value trong appsettings.json của WebAPI project, không lấy được các key-value từ appsettings.json trong Application project, Infrastructure project

            // Add HttpContextAccessor for CurrentUserService
            builder.Services.AddHttpContextAccessor();

            // API Versioning
            builder.Services.AddApiVersioning(options =>
            {
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1, 0);
                options.ReportApiVersions = true;
            })
            .AddApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV"; // v1, v1.0
                options.SubstituteApiVersionInUrl = true;
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            // register Swagger sử dụng thông tin API custom
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Restaurant Management API",
                    Version = "v1",
                    Description = "Restaurant Management API",
                    Contact = new OpenApiContact { Name = "ANVV" }
                });

                // JWT Bearer authentication for Swagger
                var bearerScheme = new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                };

                options.AddSecurityDefinition("Bearer", bearerScheme);
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    { bearerScheme, new string[] { } }
                });

                // include XML comments (if generated)
                try
                {
                    var xmlFile = Path.Combine(AppContext.BaseDirectory, "RestaurantManagementApp.WebAPI.xml");
                    if (File.Exists(xmlFile)) options.IncludeXmlComments(xmlFile);
                }
                catch { }
            });

            // Cấu hình JWT Authentication
            builder.Services.AddJwtAuthentication(builder.Configuration);

            // Cấu hình RBAC Authorization
            builder.Services.AddPermissionBasedAuthorization();

            var app = builder.Build();
            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();

                // seed data
                SeedData.EnsureSeedData(app);
            }

            // ==== Configure the HTTP request pipeline ====

            // Global exception handling middleware first // custom
            app.UseExceptionHandling();

            // CORS middleware
            if (app.Environment.IsDevelopment())
            {
                app.UseCors("AllowAll");
            }
            else
            {
                app.UseCors("AllowReactApp"); // for production, etc.
            }

            // Block denied IPs early
            app.UseIpBlocking();

            // Prevent duplicate requests on sensitive endpoints (POST/PUT/PATCH/DELETE)
            app.UseDuplicateRequestPrevention();

            // Authentication middleware // built-in JwtBearer
            app.UseAuthentication();

            // Custom JWT middleware (không cần nữa khi dùng UseAuthentication)
            // app.UseMiddleware<JwtMiddleware>();

            // ép HTTP -> HTTPS
            app.UseHttpsRedirection();

            // Authorization middleware
            app.UseAuthorization();
            // Authorization flow:
            // 1. Request đến controller có [Authorize(Policy = "Permission:Order.Create")]
            // 2. UseAuthorization() middleware (built-in) bắt được
            // 3. Gọi PermissionPolicyProvider.GetPolicyAsync() (đã custom)
            // 4. Tạo policy với PermissionRequirement (đã custom)
            // 5. Gọi PermissionAuthorizationHandler.HandleRequirementAsync() (đã custom)
            // 6. Handler kiểm tra claims hoặc DB và quyết định Succeed/Fail (đã custom)

            // Filter sensitive fields in JSON responses for configured paths
            app.UseResponseFiltering();

            // đăng ký các route của controller Web API vào endpoint routing system // tạo danh sách endpoints
            app.MapControllers();

            app.Run();
        }
    }
}
