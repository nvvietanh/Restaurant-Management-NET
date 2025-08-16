using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;

namespace RestaurantManagement.ConsoleApp.Data.Ef
{
    /// <summary>
    /// Design-time factory so 'dotnet ef' can create the DbContext without Program.cs
    /// </summary>
    internal class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<RestaurantDbContext>
    {
        public RestaurantDbContext CreateDbContext(string[] args)
        {
            // Build configuration (appsettings.json in output or project root)
            var basePath = Directory.GetCurrentDirectory();
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath)
                .AddJsonFile("appsettings.json", optional: true)
                .AddEnvironmentVariables();
            var config = builder.Build();

            var connStr = config.GetConnectionString("RestaurantDb")
                ?? Environment.GetEnvironmentVariable("RESTAURANT_DB_CONNECTION")
                ?? "Server=.\\FINTERN;Database=RestaurantDb;Trusted_Connection=True;TrustServerCertificate=True";

            var optionsBuilder = new DbContextOptionsBuilder<RestaurantDbContext>();
            optionsBuilder.UseSqlServer(connStr);
            return new RestaurantDbContext(optionsBuilder.Options);
        }
    }
}
