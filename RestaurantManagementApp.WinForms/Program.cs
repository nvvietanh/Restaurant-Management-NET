using System.Windows.Forms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AutoMapper;
using RestaurantManagementApp.Application.DependencyInjection;
using RestaurantManagementApp.Infrastructure.DependencyInjection;
using RestaurantManagementApp.WinForms.Helpers;
// Legacy forms removed - using Modules instead

namespace RestaurantManagementApp.WinForms;

static class Program
{
    public static IServiceProvider? ServiceProvider { get; private set; }
    public static IConfiguration? Configuration { get; private set; }

    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // Initialize global exception handler
        ExceptionHandler.Initialize();

        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Build configuration
        Configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production"}.json", optional: true)
            .Build();

        // Setup Dependency Injection
        var services = new ServiceCollection();
        ConfigureServices(services);
        ServiceProvider = services.BuildServiceProvider();

        // Run the application with MainForm
        var mainForm = ServiceProvider.GetRequiredService<MainForm>();
        System.Windows.Forms.Application.Run(mainForm);
    }

        private static void ConfigureServices(IServiceCollection services)
        {
        // Register configuration
        services.AddSingleton<IConfiguration>(Configuration!);

        // Register Infrastructure services (DbContext, Repositories, Services)
        services.AddInfrastructure(Configuration!);

        // Register Application services
        services.AddApplication(Configuration!);

    // Register Forms
    services.AddTransient<MainForm>();
        
    // Register NEW Catalog Forms (NO LEGACY!)
    services.AddTransient<Modules.Catalog.Item.ItemEditForm>();
    services.AddTransient<Modules.Catalog.Item.ItemCategoryAssignmentForm>();
    services.AddTransient<Modules.Catalog.Item.ItemPriceManagementForm>();
    services.AddTransient<Modules.Catalog.Item.ItemPriceEditForm>();
    services.AddTransient<Modules.Catalog.Category.CategoryEditForm>();

    // AutoMapper - register MapperConfiguration and IMapper manually to avoid extra extension dependency
    var mapperConfig = new MapperConfiguration(cfg =>
    {
        cfg.AddProfile<RestaurantManagementApp.WinForms.Mapping.CatalogMappingProfile>();
    });
    var mapper = mapperConfig.CreateMapper();
    services.AddSingleton(mapper);

    // Presenters and ViewModels
    services.AddTransient<Presenters.CatalogPresenter>();
    services.AddTransient<Presenters.CategoryPresenter>();
    services.AddTransient<ViewModels.CatalogViewModel>();
    services.AddTransient<ViewModels.CategoryManagementViewModel>();
    }

    /// <summary>
    /// Helper method to resolve services from DI container
    /// </summary>
    public static T GetService<T>() where T : notnull
    {
        if (ServiceProvider == null)
            throw new InvalidOperationException("ServiceProvider is not initialized");

        return ServiceProvider.GetRequiredService<T>();
    }
}
