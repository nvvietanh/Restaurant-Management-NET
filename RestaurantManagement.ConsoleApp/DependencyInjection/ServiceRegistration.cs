using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Business.Services;
using RestaurantManagement.ConsoleApp.Business.Services.Contracts;

namespace TaxManagement.DependencyInjection
{
    /// <summary>
    /// Manual service registration without framework dependency
    /// </summary>
    public static class ServiceRegistration
    {
        /// <summary>
        /// Builds the service container with all necessary services
        /// </summary>
        /// <param name="config">Application configuration</param>
        /// <returns>Service container</returns>
        public static ServiceContainer BuildServiceContainer()
        {
            var container = new ServiceContainer();

            // Register configuration as singleton
            //container.RegisterSingleton(config);

            // Register database services based on provider
            //RegisterDatabaseServices(container, config);

            // Register EF repositories
            RegisterEfRepositories(container);

            // Register business services
            RegisterBusinessServices(container);

            return container;
        }

        // Register EF-based repositories and DbContext
        private static void RegisterEfRepositories(ServiceContainer container)
        {
            // Create DbContext using the design-time factory (reads appsettings or env vars)
            var factory = new RestaurantManagement.ConsoleApp.Data.Ef.DesignTimeDbContextFactory();
            var db = factory.CreateDbContext(Array.Empty<string>());

            // Register DbContext as singleton
            container.RegisterSingleton<RestaurantManagement.ConsoleApp.Data.Ef.RestaurantDbContext>(() => db);

            // Register EF repositories (transient)
            container.RegisterTransient<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.ICustomerRepository>(() =>
                new RestaurantManagement.ConsoleApp.Data.Repositories.Ef.CustomerRepositoryEf(db));

            container.RegisterTransient<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.ITableRepository>(() =>
                new RestaurantManagement.ConsoleApp.Data.Repositories.Ef.TableRepositoryEf(db));

            container.RegisterTransient<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.IMenuRepository>(() =>
                new RestaurantManagement.ConsoleApp.Data.Repositories.Ef.MenuRepositoryEf(db));

            container.RegisterTransient<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.IOrderRepository>(() =>
                new RestaurantManagement.ConsoleApp.Data.Repositories.Ef.OrderRepositoryEf(db));

            container.RegisterTransient<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.IReservationRepository>(() =>
                new RestaurantManagement.ConsoleApp.Data.Repositories.Ef.ReservationRepositoryEf(db));

            container.RegisterTransient<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.IBillRepository>(() =>
                new RestaurantManagement.ConsoleApp.Data.Repositories.Ef.BillRepositoryEf(db));
        }

        /// <summary>
        /// Registers database services based on the configured provider
        /// </summary>
        /// <param name="container">Service container</param>
        /// <param name="config">Application configuration</param>
        // private static void RegisterDatabaseServices(ServiceContainer container, AppConfiguration config)
        // {
        //     switch (config.DatabaseProvider.ToLowerInvariant())
        //     {
        //         case "mongodb":
        //             RegisterMongoDbServices(container, config);
        //             break;
        //         case "sqlserver":
        //             throw new NotImplementedException("SQL Server support not implemented yet");
        //         case "mysql":
        //             throw new NotImplementedException("MySQL support not implemented yet");
        //         default:
        //             throw new NotSupportedException($"Database provider '{config.DatabaseProvider}' is not supported");
        //     }
        // }

        /// <summary>
        /// Registers business services. This method registers all business services that depend on repositories.
        /// </summary>
        /// <param name="container">Service container</param>
        private static void RegisterBusinessServices(ServiceContainer container)
        {
            // Customer service
            container.RegisterTransient<ICustomerService>(() =>
            {
                var repo = container.Resolve<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.ICustomerRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.CustomerService(repo);
            });

            // Table service
            container.RegisterTransient<ITableService>(() =>
            {
                var repo = container.Resolve<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.ITableRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.TableService(repo);
            });

            // Menu service
            container.RegisterTransient<IMenuService>(() =>
            {
                var repo = container.Resolve<RestaurantManagement.ConsoleApp.Data.Repositories.Contracts.IMenuRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.MenuService(repo);
            });

            // Order service
            container.RegisterTransient<IOrderService>(() =>
            {
                var orderRepo = container.Resolve<IOrderRepository>();
                var menuRepo = container.Resolve<IMenuRepository>();
                var tableRepo = container.Resolve<ITableRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.OrderService(orderRepo, menuRepo, tableRepo);
            });

            // Reservation service
            container.RegisterTransient<IReservationService>(() =>
            {
                var reservationRepo = container.Resolve<IReservationRepository>();
                var tableRepo = container.Resolve<ITableRepository>();
                var customerRepo = container.Resolve<ICustomerRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.ReservationService(reservationRepo, tableRepo, customerRepo);
            });

            // Bill service
            container.RegisterTransient<IBillService>(() =>
            {
                var billRepo = container.Resolve<IBillRepository>();
                var orderRepo = container.Resolve<IOrderRepository>();
                var tableRepo = container.Resolve<ITableRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.BillService(billRepo, orderRepo, tableRepo);
            });

            // Statistics service
            container.RegisterTransient<IStatisticsService>(() =>
            {
                var orderRepo = container.Resolve<IOrderRepository>();
                var billRepo = container.Resolve<IBillRepository>();
                var menuRepo = container.Resolve<IMenuRepository>();
                return new RestaurantManagement.ConsoleApp.Business.Services.StatisticsService(orderRepo, billRepo, menuRepo);
            });
        }

        
    }

}
