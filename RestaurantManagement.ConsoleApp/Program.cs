using RestaurantManagement.ConsoleApp.Business.Factories;
using RestaurantManagement.ConsoleApp.Business.Services;
using RestaurantManagement.ConsoleApp.Business.Validators;
using RestaurantManagement.ConsoleApp.Data.Repositories.InMemory;
using RestaurantManagement.ConsoleApp.Presentation.Controllers;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using RestaurantManagement.ConsoleApp.Data.Repositories.Ef;
using RestaurantManagement.ConsoleApp.Data.Ef;
using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using Microsoft.EntityFrameworkCore; // Add EF Core namespace so UseSqlServer extension is in scope
using RestaurantManagement.ConsoleApp.Model.Restaurant; // For entities in EF seeding
using RestaurantManagement.ConsoleApp.Model;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Business.Services.Contracts; // add employee models
using TaxManagement.DependencyInjection;

namespace RestaurantManagement.ConsoleApp
{
    /// <summary>
    /// Entry point for the restaurant management console application.
    /// This file is responsible for:
    /// - Setting culture for currency and date formatting.
    /// - Loading EF connection string (if available) or falling back to in-memory repositories.
    /// - Creating DbContext, applying migrations and checking connectivity.
    /// - Deciding whether to seed sample data (EF or in-memory).
    /// - Building the custom DI container and resolving business services.
    /// - Constructing the main controller and starting the application loop.
    ///
    /// Design notes:
    /// - When a valid connection string is provided and DbContext can connect, EF repositories are used.
    /// - Otherwise the application uses in-memory repositories and initializes demo data.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Application entry point.
        /// </summary>
        static void Main(string[] args)
        {
            // To use '$' currency
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en-US");

            try
            {
                while (true)
                {
                    // Create console input/output handlers
                    IConsoleInputHandler inputHandler = new ConsoleInputHandler();
                    IConsoleOutputHandler outputHandler = new ConsoleOutputHandler();

                    // Console.WriteLine("Select a function:");
                    // Console.WriteLine("1. Employee Management");
                    // Console.WriteLine("2. Restaurant Management");
                    // Console.WriteLine("0. Exit");
                    // Console.WriteLine("Enter choice:");

                    // var choice = Console.ReadLine();

                    // if (choice == "1")
                    // {
                    //     RunEmployeeManagement(inputHandler, outputHandler);
                    // }
                    // else if (choice == "2")
                    // {
                        RunRestaurantManagement(inputHandler, outputHandler);
                    // }
                    // else if (choice == "0")
                    // {
                    //     Console.WriteLine("Exiting application...");
                    //     break;
                    // }
                    // else
                    // {
                    //     Console.WriteLine("Invalid choice. Please choose again.");
                    // }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Startup failed: {ex.Message}");
                Console.WriteLine("Press any key to exit...");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Optional flow to run employee management separately.
        /// This method builds an EmployeeController and runs it independently.
        /// </summary>
        static void RunEmployeeManagement(IConsoleInputHandler inputHandler, IConsoleOutputHandler outputHandler)
        {
            // Build EmployeeController and run (standalone). Keep as separate option.
            var (controller, _) = BuildEmployeeController(inputHandler, outputHandler, showInitMessages: true);
            controller.Run();
        }

        /// <summary>
        /// Main flow for restaurant management:
        /// - Load connection string from appsettings.json or RESTAURANT_DB_CONNECTION environment variable.
        /// - If a connection string exists: create DbContext, apply migrations and check connectivity.
        /// - Depending on connectivity, choose EF-based repositories or in-memory fallbacks.
        /// - If using EF, inspect tables and optionally seed sample data (controlled via FORCE_EF_SEED).
        /// - Build custom DI container, resolve services and construct the main controller.
        /// </summary>
        static void RunRestaurantManagement(IConsoleInputHandler inputHandler, IConsoleOutputHandler outputHandler)
        {
            // Load connection string priority: appsettings.json -> env var -> null
            string? connStr = null;
            try
            {
                var appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(appSettingsPath))
                {
                    var json = File.ReadAllText(appSettingsPath);
                    using var doc = JsonDocument.Parse(json);
                    if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs) && cs.TryGetProperty("RestaurantDb", out var value))
                    {
                        connStr = value.GetString();
                    }
                }
            }
            catch { }

            connStr ??= Environment.GetEnvironmentVariable("RESTAURANT_DB_CONNECTION");

            ICustomerRepository customerRepository;
            ITableRepository tableRepository;
            IMenuRepository menuRepository;
            IOrderRepository orderRepository;
            IReservationRepository reservationRepository;
            IBillRepository billRepository;

            RestaurantDbContext? db = null;
            var useEf = false;

            if (!string.IsNullOrWhiteSpace(connStr))
            {
                var options = new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<RestaurantDbContext>()
                    .UseSqlServer(connStr)
                    .Options;
                db = new RestaurantDbContext(options);

                try
                {
                    Console.WriteLine("Initializing database (migrate + connect check)...");
                    db.Database.Migrate();
                    useEf = db.Database.CanConnect();
                    Console.WriteLine(useEf ? "Database connected." : "Database not reachable. Using in-memory repositories.");
                    Console.ReadKey();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Database initialization failed: {ex.Message}");
                    useEf = false;
                    Console.ReadKey();
                }
            }

            if (useEf && db != null)
            {
                // EF repositories
                customerRepository = new CustomerRepositoryEf(db);
                tableRepository = new TableRepositoryEf(db);
                menuRepository = new MenuRepositoryEf(db);
                orderRepository = new OrderRepositoryEf(db);
                reservationRepository = new ReservationRepositoryEf(db);
                billRepository = new BillRepositoryEf(db);
                // Employee repository is processed in BuildEmployeeController because the initialization logic is slightly different

                // Debug: output some basic information before deciding whether to seed data
                try
                {
                    var customersAny = db.Customers.Any();
                    var itemsAny = db.MenuItems.Any();
                    var ordersAny = db.Orders.Any();
                    var billsAny = db.Bills.Any();
                    var reservationsAny = db.Reservations.Any();
                    var employeesAny = db.Employees.Any();
                    Console.WriteLine($"[DEBUG] ConnectionString = {db.Database.GetConnectionString()}");
                    Console.WriteLine($"[DEBUG] CustomersAny={customersAny} MenuItemsAny={itemsAny} OrdersAny={ordersAny} BillsAny={billsAny} ReservationsAny={reservationsAny} EmployeesAny={employeesAny}");

                    var forceSeed = string.Equals(Environment.GetEnvironmentVariable("FORCE_EF_SEED"), "1", StringComparison.OrdinalIgnoreCase);
                    if (forceSeed)
                    {
                        Console.WriteLine("FORCE_EF_SEED=1 => Forcing EF seed (existing data may duplicate if not cleaned).");
                        SeedEfDatabase(db);
                        Console.WriteLine("EF database force seed completed.");
                    }
                    else if (!customersAny && !itemsAny || !ordersAny || !billsAny || !reservationsAny || !employeesAny)
                    {
                        Console.WriteLine("Seeding database with sample data (EF) because one or more core tables are empty...");
                        SeedEfDatabase(db);
                        Console.WriteLine("EF database seed completed.");
                    }
                    else
                    {
                        Console.WriteLine("EF database already has data -> skip seed. (Set FORCE_EF_SEED=1 to force)");
                    }

                    // Post-seed (or skip) counts
                    Console.WriteLine($"[POST-SEED COUNTS] Customers={db.Customers.Count()} Items={db.MenuItems.Count()} Orders={db.Orders.Count()} Bills={db.Bills.Count()} Reservations={db.Reservations.Count()} Employees={db.Employees.Count()}");
                    Console.ReadKey();
                }
                catch (Exception seedEx)
                {
                    Console.WriteLine($"EF seeding skipped due to error: {seedEx.Message}\n{seedEx}");
                    Console.ReadKey();
                }
            }
            else
            {
                // If DbContext is created but not used: dispose to avoid leak
                db?.Dispose();
                db = null;

                // Fallback: create in-memory repositories for easy demo and offline testing
                customerRepository = new CustomerRepository();
                tableRepository = new TableRepository();
                menuRepository = new MenuRepository();
                orderRepository = new OrderRepository();
                reservationRepository = new ReservationRepository();
                billRepository = new BillRepository();
            }

            // Initialize services
            ICustomerService customerService = new CustomerService(customerRepository);
            ITableService tableService = new TableService(tableRepository);
            IMenuService menuService = new MenuService(menuRepository);
            IOrderService orderService = new OrderService(orderRepository, menuRepository, tableRepository);
            IReservationService reservationService = new ReservationService(reservationRepository, tableRepository, customerRepository);
            IBillService billService = new BillService(billRepository, orderRepository, tableRepository);
            IStatisticsService statisticsService = new StatisticsService(orderRepository, billRepository, menuRepository);

            // Resolve services from the DI container
            //var container = ServiceRegistration.BuildServiceContainer();

            // Resolve business services from container
            //ICustomerService customerService = container.Resolve<ICustomerService>();
            //ITableService tableService = container.Resolve<ITableService>();
            //IMenuService menuService = container.Resolve<IMenuService>();
            //IOrderService orderService = container.Resolve<IOrderService>();
            //IReservationService reservationService = container.Resolve<IReservationService>();
            //IBillService billService = container.Resolve<IBillService>();
            //IStatisticsService statisticsService = container.Resolve<IStatisticsService>();

            var (employeeController, employeeService) = BuildEmployeeController(inputHandler, outputHandler, showInitMessages: false, db);

            // If using in-memory repositories, initialize mock data
            if (db == null)
            {
                InitializeRestaurantMockData(customerRepository, tableRepository, menuRepository, orderRepository, billRepository, employeeService);
            }

            // Construct the main controller with all services
            var controller = new RestaurantController(
                customerService,
                tableService,
                menuService,
                orderService,
                reservationService,
                billService,
                inputHandler,
                outputHandler,
                statisticsService,
                employeeController);

            // Run the application
            controller.Run();
        }

        /// <summary>
        /// Build EmployeeController with its dependency.
        /// </summary>
        private static (EmployeeController controller, IEmployeeService service) BuildEmployeeController(
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler,
            bool showInitMessages,
            RestaurantDbContext? db = null)
        {
            // Initialize dependencies for Employee Management
            IEmployeeValidator validator = new EmployeeValidator();
            IEmployeeService employeeService = db != null
                ? new EmployeeService(new EmployeeRepositoryEf(db))
                : new EmployeeService();

            if (inputHandler is ConsoleInputHandler consoleInputHandler)
            {
                consoleInputHandler.SetEmployeeValidator(validator);
            }

            IEmployeeFactory employeeFactory = new EmployeeFactory(inputHandler);

            // Initialize mock data for testing and demonstration
            if (employeeService is EmployeeService service && db == null)
            {
                service.InitializeMockData();
                if (showInitMessages)
                {
                    Console.WriteLine("Mock data initialized successfully.");
                    Console.WriteLine($"Total employees loaded: {service.GetEmployeeCount()}");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }

            // Create controller with dependencies
            var controller = new EmployeeController(
                employeeService,
                validator,
                inputHandler,
                outputHandler,
                employeeFactory);

            return (controller, employeeService);
        }

        /// <summary>
        /// Mock data when using in-memory repository.
        /// </summary>
        static void InitializeRestaurantMockData(
            ICustomerRepository customerRepository,
            ITableRepository tableRepository,
            IMenuRepository menuRepository,
            IOrderRepository orderRepository,
            IBillRepository billRepository,
            IEmployeeService employeeService)
        {
            try
            {
                // Add sample customers
                var customer1 = new Model.Restaurant.Customer("Nguyễn Văn A", "0901234567")
                {
                    Email = "nguyenvana@example.com",
                    BirthDate = new DateTime(1990, 5, 15),
                    Address = "123 Đường ABC, Quận 1, TP.HCM",
                    LoyaltyPoints = 50
                };

                var customer2 = new Model.Restaurant.Customer("Trần Thị B", "0912345678")
                {
                    Email = "tranthib@example.com",
                    BirthDate = new DateTime(1985, 8, 20),
                    Address = "456 Đường XYZ, Quận 2, TP.HCM",
                    LoyaltyPoints = 120,
                    IsMember = true
                };

                var customer3 = new Model.Restaurant.Customer("Lê Văn C", "0923456789")
                {
                    Email = "levanc@example.com",
                    Address = "789 Đường DEF, Quận 3, TP.HCM"
                };

                customerRepository.Add(customer1);
                customerRepository.Add(customer2);
                customerRepository.Add(customer3);

                // Add sample tables
                for (int i = 1; i <= 12; i++)
                {
                    var capacity = i <= 6 ? 4 : (i <= 10 ? 6 : 10);
                    var location = i <= 4 ? "Floor 1 - Garden area" :
                                 (i <= 8 ? "Floor 1 - Indoor area" : "Floor 2");

                    var table = new Model.Restaurant.Table(i, capacity, location);
                    tableRepository.Add(table);
                }

                // Add sample menu categories
                var appetizers = new Model.Restaurant.MenuCategory("Appetizers", "Special starter dishes", 1);
                var mainCourses = new Model.Restaurant.MenuCategory("Main Courses", "Main dishes", 2);
                var seafood = new Model.Restaurant.MenuCategory("Seafood", "Fresh seafood dishes", 3);
                var desserts = new Model.Restaurant.MenuCategory("Desserts", "Sweet desserts", 4);
                var drinks = new Model.Restaurant.MenuCategory("Drinks", "Beverages", 5);

                menuRepository.AddCategory(appetizers);
                menuRepository.AddCategory(mainCourses);
                menuRepository.AddCategory(seafood);
                menuRepository.AddCategory(desserts);
                menuRepository.AddCategory(drinks);

                // Add sample menu items
                var salad = new Model.Restaurant.MenuItem("Mixed Salad", "Fresh vegetable salad", 60000m, appetizers.Id)
                {
                    IsVegetarian = true,
                    PreparationTimeMinutes = 10,
                    ImageUrl = "images/salad.jpg"
                };

                var springRolls = new Model.Restaurant.MenuItem("Fresh Spring Rolls", "Fresh spring rolls with pork and vegetable", 80000m, appetizers.Id)
                {
                    PreparationTimeMinutes = 15,
                    ImageUrl = "images/spring_rolls.jpg"
                };

                var beefSteak = new Model.Restaurant.MenuItem("Beef Steak", "beef with potatoes", 180000m, mainCourses.Id)
                {
                    PreparationTimeMinutes = 20,
                    ImageUrl = "images/beef_steak.jpg"
                };

                var chickenRice = new Model.Restaurant.MenuItem("Crispy Chicken Rice", "Rice with crispy fried chicken", 95000m, mainCourses.Id)
                {
                    PreparationTimeMinutes = 18,
                    ImageUrl = "images/chicken_rice.jpg"
                };

                var grilledFish = new Model.Restaurant.MenuItem("Grilled Fish", "Grilled fish with chili salt", 150000m, seafood.Id)
                {
                    IsSpicy = true,
                    PreparationTimeMinutes = 25,
                    ImageUrl = "images/grilled_fish.jpg"
                };

                var fruitPlatter = new Model.Restaurant.MenuItem("Fruit Platter", "Seasonal fresh fruit", 70000m, desserts.Id)
                {
                    IsVegetarian = true,
                    PreparationTimeMinutes = 10,
                    ImageUrl = "images/fruit_platter.jpg"
                };

                var coffee = new Model.Restaurant.MenuItem("Iced Milk Coffee", "Vietnamese coffee with condensed milk", 35000m, drinks.Id)
                {
                    PreparationTimeMinutes = 5,
                    ImageUrl = "images/coffee.jpg"
                };

                var tea = new Model.Restaurant.MenuItem("Peach Orange Lemongrass Tea", "Peach tea with orange and fresh lemongrass", 45000m, drinks.Id)
                {
                    PreparationTimeMinutes = 8,
                    ImageUrl = "images/tea.jpg"
                };

                var lemonJuice = new Model.Restaurant.MenuItem("Lemon Juice", "Fresh squeezed lemon juice", 30000m, drinks.Id)
                {
                    PreparationTimeMinutes = 4
                };
                var tiramisu = new Model.Restaurant.MenuItem("Tiramisu", "Classic Italian dessert", 85000m, desserts.Id)
                {
                    PreparationTimeMinutes = 12
                };
                var garlicBread = new Model.Restaurant.MenuItem("Garlic Bread", "Toasted bread with garlic butter", 50000m, appetizers.Id)
                {
                    PreparationTimeMinutes = 8
                };
                var friedRice = new Model.Restaurant.MenuItem("Seafood Fried Rice", "Fried rice with mixed seafood", 110000m, mainCourses.Id)
                {
                    PreparationTimeMinutes = 15
                };

                // Item Options 
                beefSteak.Options.Add(new Model.Restaurant.MenuItemOption
                {
                    Name = "Rare",
                    AdditionalPrice = 0,
                    IsDefault = true
                });
                beefSteak.Options.Add(new Model.Restaurant.MenuItemOption
                {
                    Name = "Medium",
                    AdditionalPrice = 0,
                    IsDefault = false
                });
                beefSteak.Options.Add(new Model.Restaurant.MenuItemOption
                {
                    Name = "Well-done",
                    AdditionalPrice = 0,
                    IsDefault = false
                });
                beefSteak.Options.Add(new Model.Restaurant.MenuItemOption
                {
                    Name = "Extra cheese",
                    AdditionalPrice = 15000m,
                    IsDefault = false
                });
                coffee.Options.Add(new Model.Restaurant.MenuItemOption
                {
                    Name = "Less ice",
                    AdditionalPrice = 0,
                    IsDefault = false
                });
                coffee.Options.Add(new Model.Restaurant.MenuItemOption
                {
                    Name = "No sugar",
                    AdditionalPrice = 0,
                    IsDefault = false
                });

                // Add to repository
                menuRepository.AddItem(salad);
                menuRepository.AddItem(springRolls);
                menuRepository.AddItem(garlicBread);
                menuRepository.AddItem(beefSteak);
                menuRepository.AddItem(chickenRice);
                menuRepository.AddItem(friedRice);
                menuRepository.AddItem(grilledFish);
                menuRepository.AddItem(fruitPlatter);
                menuRepository.AddItem(tiramisu);
                menuRepository.AddItem(coffee);
                menuRepository.AddItem(tea);
                menuRepository.AddItem(lemonJuice);

                // ===== Seed Orders and Bills  =====
                var allMenuItems = menuRepository.GetAllItems();
                var itemsList = new System.Collections.Generic.List<Model.Restaurant.MenuItem>(allMenuItems);
                if (itemsList.Count < 4) return; // nothing to seed

                var rnd = new Random(12345);
                string[] serverIds = new[] { "server-001", "server-002", "server-003" };
                string[] cashierIds = new[] { "cashier-01", "cashier-02" };

                // Create 12 orders across the last 10 days
                for (int d = 0; d < 12; d++)
                {
                    // pick a table
                    var tableIndex = 1 + (d % 12);
                    var tableId = tableIndex.ToString(); // Table.Id is Guid string, not number. Fix by retrieving from repo.
                }

                // Build a table id lookup from repository
                var tables = tableRepository.GetAll();
                var tableIds = new System.Collections.Generic.List<string>();
                foreach (var t in tables)
                {
                    tableIds.Add(t.Id);
                }

                for (int d = 0; d < 12; d++)
                {
                    var order = new Model.Restaurant.Order(
                        tableIds[rnd.Next(tableIds.Count)],
                        serverIds[rnd.Next(serverIds.Length)]);

                    // set OrderTime spread over last days
                    order.OrderTime = DateTime.Today.AddDays(-rnd.Next(0, 10)).AddHours(rnd.Next(10, 22));

                    // Add 2-4 items per order
                    int itemCount = rnd.Next(2, 5);
                    for (int k = 0; k < itemCount; k++)
                    {
                        var mi = itemsList[rnd.Next(itemsList.Count)];
                        int qty = rnd.Next(1, 4);
                        var oi = new Model.Restaurant.OrderItem(mi.Id, mi.Name, qty, mi.Price);
                        oi.OrderId = order.Id;
                        order.AddItem(oi);
                    }

                    // Complete some orders
                    if (rnd.NextDouble() > 0.2)
                    {
                        order.UpdateStatus(Model.Restaurant.OrderStatus.Completed);
                        order.CompletedTime = order.OrderTime.AddHours(rnd.Next(1, 3));
                    }

                    orderRepository.Add(order);

                    // Create bill for most orders
                    if (rnd.NextDouble() > 0.15)
                    {
                        var bill = new Model.Restaurant.Bill(order.Id, order.TableId, cashierIds[rnd.Next(cashierIds.Length)], order.TotalAmount);
                        // randomize bill time close to order time
                        bill.BillTime = order.CompletedTime ?? order.OrderTime.AddHours(1);

                        // sometimes discount
                        if (rnd.NextDouble() > 0.7)
                        {
                            bill.ApplyDiscount(Math.Round(order.TotalAmount * 0.05m, 0));
                        }

                        // some bills paid, some unpaid
                        if (rnd.NextDouble() > 0.3)
                        {
                            bill.MarkAsPaid(rnd.NextDouble() > 0.5 ? Model.Restaurant.PaymentMethod.Cash : Model.Restaurant.PaymentMethod.Card);
                        }

                        billRepository.Add(bill);
                    }
                }

                Console.WriteLine("Sample data for the restaurant has been initialized successfully.");
                Console.WriteLine($"- {customerRepository.GetAll().Count()} customers");
                Console.WriteLine($"- {tableRepository.GetAll().Count()} tables");
                Console.WriteLine($"- {menuRepository.GetAllCategories().Count()} menu categories");
                Console.WriteLine($"- {menuRepository.GetAllItems().Count()} menu items");
                Console.WriteLine($"- {orderRepository.GetAll().Count()} orders (with items)");
                Console.WriteLine($"- {billRepository.GetAll().Count()} bills (paid and unpaid)");
                Console.WriteLine($"- {employeeService.GetEmployeeCount()} employees");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while initializing sample data: {ex.Message}");
                Console.ReadKey();
            }
        }

        /// <summary>
        /// Seed sample data directly into the EF DbContext.
        /// Uses SaveChanges at strategic points to ensure identity values are available for related entities.
        /// </summary>
        private static void SeedEfDatabase(RestaurantDbContext db)
        {
            // --- Employees (create first so their Ids can be referenced) ---
            if (!db.Employees.Any())
            {
                var employees = new Employee[]
                {
                    new HourlyEmployee("SSN-H-001","Alice","Nguyen") { Id = "server-001", Wage = 15, WorkingHour = 38, Email="alice@example.com", Phone="0901111111", BirthDate=new DateTime(1995,3,12)},
                    new HourlyEmployee("SSN-H-002","Bob","Tran") { Id = "server-002", Wage = 16, WorkingHour = 40, Email="bob@example.com", Phone="0902222222", BirthDate=new DateTime(1992,7,5)},
                    new HourlyEmployee("SSN-H-003","Carol","Le") { Id = "server-003", Wage = 14.5, WorkingHour = 36, Email="carol@example.com", Phone="0903333333", BirthDate=new DateTime(1998,11,22)},
                    new SalariedEmployee("SSN-S-001","David","Pham", 0.05, 12000, 1800) { Id = "cashier-01", Email="david@example.com", Phone="0904444444", BirthDate=new DateTime(1990,1,10)},
                    new SalariedEmployee("SSN-S-002","Emma","Ho", 0.04, 10000, 1700) { Id = "cashier-02", Email="emma@example.com", Phone="0905555555", BirthDate=new DateTime(1991,4,18)}
                };
                db.Employees.AddRange(employees);
                db.SaveChanges(); // ensure they exist
            }

            // Customers
            var customers = new[]
            {
                new Customer("Nguyễn Văn A", "0901234567") { Email="nguyenvana@example.com", BirthDate=new DateTime(1990,5,15), Address="123 Đường ABC, Quận 1, TP.HCM", LoyaltyPoints=50 },
                new Customer("Trần Thị B", "0912345678") { Email="tranthib@example.com", BirthDate=new DateTime(1985,8,20), Address="456 Đường XYZ, Quận 2, TP.HCM", LoyaltyPoints=120, IsMember=true },
                new Customer("Lê Văn C", "0923456789") { Email="levanc@example.com", Address="789 Đường DEF, Quận 3, TP.HCM" }
            };
            db.Customers.AddRange(customers);

            // Tables (keep local list before SaveChanges)
            var tableList = new List<Table>();
            for (int i = 1; i <= 12; i++)
            {
                var capacity = i <= 6 ? 4 : (i <= 10 ? 6 : 10);
                var location = i <= 4 ? "Floor 1 - Garden area" : (i <= 8 ? "Floor 1 - Indoor area" : "Floor 2");
                var t = new Table(i, capacity, location);
                tableList.Add(t);
                db.Tables.Add(t);
            }

            // Categories
            var appetizers = new MenuCategory("Appetizers", "Special starter dishes", 1);
            var mainCourses = new MenuCategory("Main Courses", "Main dishes", 2);
            var seafood = new MenuCategory("Seafood", "Fresh seafood dishes", 3);
            var desserts = new MenuCategory("Desserts", "Sweet desserts", 4);
            var drinks = new MenuCategory("Drinks", "Beverages", 5);
            db.MenuCategories.AddRange(appetizers, mainCourses, seafood, desserts, drinks);

            // Items (keep local list)
            var itemList = new List<MenuItem>();
            MenuItem AddItem(MenuItem mi){ if (string.IsNullOrWhiteSpace(mi.ImageUrl)) mi.ImageUrl = "images/placeholder.jpg"; itemList.Add(mi); db.MenuItems.Add(mi); return mi; }
            AddItem(new MenuItem("Mixed Salad", "Fresh vegetable salad", 60000m, appetizers.Id){ IsVegetarian=true, PreparationTimeMinutes=10, ImageUrl="images/salad.jpg"});
            AddItem(new MenuItem("Fresh Spring Rolls", "Fresh spring rolls with pork and vegetable", 80000m, appetizers.Id){ PreparationTimeMinutes=15, ImageUrl="images/spring_rolls.jpg"});
            var beefSteak = AddItem(new MenuItem("Beef Steak", "beef with potatoes", 180000m, mainCourses.Id){ PreparationTimeMinutes=20, ImageUrl="images/beef_steak.jpg"});
            AddItem(new MenuItem("Crispy Chicken Rice", "Rice with crispy fried chicken", 95000m, mainCourses.Id){ PreparationTimeMinutes=18, ImageUrl="images/chicken_rice.jpg"});
            AddItem(new MenuItem("Grilled Fish", "Grilled fish with chili salt", 150000m, seafood.Id){ IsSpicy=true, PreparationTimeMinutes=25, ImageUrl="images/grilled_fish.jpg"});
            AddItem(new MenuItem("Fruit Platter", "Seasonal fresh fruit", 70000m, desserts.Id){ IsVegetarian=true, PreparationTimeMinutes=10, ImageUrl="images/fruit_platter.jpg"});
            var coffee = AddItem(new MenuItem("Iced Milk Coffee", "Vietnamese coffee with condensed milk", 35000m, drinks.Id){ PreparationTimeMinutes=5, ImageUrl="images/coffee.jpg"});
            AddItem(new MenuItem("Peach Orange Lemongrass Tea", "Peach tea with orange and fresh lemongrass", 45000m, drinks.Id){ PreparationTimeMinutes=8, ImageUrl="images/tea.jpg"});
            AddItem(new MenuItem("Lemon Juice", "Fresh squeezed lemon juice", 30000m, drinks.Id){ PreparationTimeMinutes=4 });
            AddItem(new MenuItem("Tiramisu", "Classic Italian dessert", 85000m, desserts.Id){ PreparationTimeMinutes=12 });
            AddItem(new MenuItem("Garlic Bread", "Toasted bread with garlic butter", 50000m, appetizers.Id){ PreparationTimeMinutes=8 });
            AddItem(new MenuItem("Seafood Fried Rice", "Fried rice with mixed seafood", 110000m, mainCourses.Id){ PreparationTimeMinutes=15 });

            // Menu Item Options
            beefSteak.Options.Add(new MenuItemOption { Name = "Rare", AdditionalPrice = 0, IsDefault = true });
            beefSteak.Options.Add(new MenuItemOption { Name = "Medium", AdditionalPrice = 0, IsDefault = false });
            beefSteak.Options.Add(new MenuItemOption { Name = "Well-done", AdditionalPrice = 0, IsDefault = false });
            beefSteak.Options.Add(new MenuItemOption { Name = "Extra cheese", AdditionalPrice = 15000m, IsDefault = false });
            coffee.Options.Add(new MenuItemOption { Name = "Less ice", AdditionalPrice = 0, IsDefault = false });
            coffee.Options.Add(new MenuItemOption { Name = "No sugar", AdditionalPrice = 0, IsDefault = false });

            // Persist base data so we can safely reference IDs (will include options via cascade)
            db.SaveChanges();

            var rnd = new Random(12345);
            // Use actual employee Ids for server/cashier arrays (TPT: use OfType instead of discriminator column)
            var serverIds = db.HourlyEmployees.Select(e => e.Id).ToArray();
            if (serverIds.Length == 0) serverIds = new [] { "server-001","server-002","server-003" };
            var cashierIds = db.SalariedEmployees.Select(e => e.Id).ToArray();
            if (cashierIds.Length == 0) cashierIds = new [] { "cashier-01","cashier-02" };

            // Reservations (sample 6)
            var reservationStatusFlow = new[] { "Pending", "Confirmed", "CheckedIn", "Completed" };
            for (int i = 0; i < 6; i++)
            {
                var cust = customers[rnd.Next(customers.Length)];
                var tbl = tableList[rnd.Next(tableList.Count)];
                var reservationTime = DateTime.Today.AddDays(rnd.Next(-2, 3)).AddHours(rnd.Next(10, 21));
                var guestCount = rnd.Next(2, 7);
                var r = new Reservation(cust.Id, tbl.Id, reservationTime, guestCount)
                {
                    SpecialRequests = rnd.NextDouble() > 0.6 ? "Window seat" : string.Empty
                };
                // Advance status randomly
                if (rnd.NextDouble() > 0.2) r.Confirm();
                if (rnd.NextDouble() > 0.5) r.CheckIn();
                if (rnd.NextDouble() > 0.6) r.Complete();
                db.Reservations.Add(r);
            }

            // Orders + OrderItems + Bills
            string[] sampleOrderNotes = { "", "No peanuts", "Extra spicy", "Less salt", "Add ice" };
            string[] sampleItemNotes = { "", "No sugar", "Less ice", "Cut smaller", "Well done" };
            string[] billNotes = { "", "VIP customer", "Used discount code", "Member points applied" };

            for (int d = 0; d < 12; d++)
            {
                var order = new Order(tableList[rnd.Next(tableList.Count)].Id, serverIds[rnd.Next(serverIds.Length)])
                {
                    OrderTime = DateTime.Today.AddDays(-rnd.Next(0, 10)).AddHours(rnd.Next(10, 22)),
                    Notes = sampleOrderNotes[rnd.Next(sampleOrderNotes.Length)]
                };
                int itemCount = rnd.Next(2,5);
                for (int k = 0; k < itemCount; k++)
                {
                    var mi = itemList[rnd.Next(itemList.Count)];
                    int qty = rnd.Next(1,4);
                    var oi = new OrderItem(mi.Id, mi.Name, qty, mi.Price){ OrderId = order.Id, SpecialInstructions = sampleItemNotes[rnd.Next(sampleItemNotes.Length)] };
                    order.AddItem(oi);
                }
                if (rnd.NextDouble() > 0.2)
                {
                    order.UpdateStatus(OrderStatus.Completed);
                    order.CompletedTime = order.OrderTime.AddHours(rnd.Next(1,3));
                }
                db.Orders.Add(order);

                if (rnd.NextDouble() > 0.15)
                {
                    var bill = new Bill(order.Id, order.TableId, cashierIds[rnd.Next(cashierIds.Length)], order.TotalAmount)
                    {
                        BillTime = order.CompletedTime ?? order.OrderTime.AddHours(1),
                        Notes = billNotes[rnd.Next(billNotes.Length)]
                    };
                    if (rnd.NextDouble() > 0.7)
                        bill.ApplyDiscount(Math.Round(order.TotalAmount * 0.05m, 0));
                    if (rnd.NextDouble() > 0.3)
                        bill.MarkAsPaid(rnd.NextDouble() > 0.5 ? PaymentMethod.Cash : PaymentMethod.Card);
                    db.Bills.Add(bill);
                }
            }

            db.SaveChanges();
        }
    }
}
