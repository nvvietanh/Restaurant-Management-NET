using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RestaurantManagementApp.Application.DependencyInjection;
using RestaurantManagementApp.Infrastructure.DependencyInjection;

namespace RestaurantManagementApp.ConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            // Build configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            // Setup Dependency Injection
            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            services.AddInfrastructure(configuration);
            services.AddApplication(configuration);

            var serviceProvider = services.BuildServiceProvider();

            // Test category save
            // await TestCategorySave.Run(serviceProvider);

            Console.ReadKey();
        }
    }
}
