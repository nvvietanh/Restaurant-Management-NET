using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Main controller for the entire restaurant management system
    /// </summary>
    internal class RestaurantController
    {
        private readonly ICustomerService _customerService;
        private readonly ITableService _tableService;
        private readonly IMenuService _menuService;
        private readonly IOrderService _orderService;
        private readonly IReservationService _reservationService;
        private readonly IBillService _billService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;
        
        // Child controllers
        private readonly CustomerController _customerController;
        private readonly TableController _tableController;
        private readonly MenuController _menuController;
        private readonly OrderController _orderController;
        private readonly ReservationController _reservationController;
        private readonly BillController _billController;
        private readonly StatisticsController _statisticsController;
        private readonly EmployeeController _employeeController; // added optional employee management

        public RestaurantController(
            ICustomerService customerService,
            ITableService tableService,
            IMenuService menuService,
            IOrderService orderService,
            IReservationService reservationService,
            IBillService billService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler,
            IStatisticsService statisticsService = null,
            EmployeeController employeeController = null)
        {
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            _tableService = tableService ?? throw new ArgumentNullException(nameof(tableService));
            _menuService = menuService ?? throw new ArgumentNullException(nameof(menuService));
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            _billService = billService ?? throw new ArgumentNullException(nameof(billService));
            _inputHandler = inputHandler ?? throw new ArgumentNullException(nameof(inputHandler));
            _outputHandler = outputHandler ?? throw new ArgumentNullException(nameof(outputHandler));

            // Initialize child controllers
            _customerController = new CustomerController(_customerService, _inputHandler, _outputHandler);
            _tableController = new TableController(_tableService, _inputHandler, _outputHandler);
            _menuController = new MenuController(_menuService, _inputHandler, _outputHandler);
            _orderController = new OrderController(_orderService, _menuService, _tableService, _inputHandler, _outputHandler);
            _reservationController = new ReservationController(_reservationService, _customerService, _tableService, _inputHandler, _outputHandler);
            _billController = new BillController(_billService, _orderService, _inputHandler, _outputHandler);
            
            if (statisticsService != null)
            {
                _statisticsController = new StatisticsController(statisticsService, _outputHandler);
            }

            // Optional: integrate employee management
            _employeeController = employeeController;
        }

        private enum MainMenuOption
        {
            Exit = 0,
            CustomerManagement = 1,
            TableManagement = 2,
            MenuManagement = 3,
            ReservationManagement = 4,
            OrderManagement = 5,
            PaymentManagement = 6,
            StatisticsAndReports = 7,
            EmployeeManagement = 8
        }

        /// <summary>
        /// Run the main interface of the restaurant management system
        /// </summary>
        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                try
                {
                    DisplayMainMenu();
                    string choiceInput = _inputHandler.GetMenuChoice("Please select a function: ");

                    if (Enum.TryParse(choiceInput, out MainMenuOption choice))
                    {
                        switch (choice)
                        {
                            case MainMenuOption.CustomerManagement:
                                _customerController.Run();
                                break;
                            case MainMenuOption.TableManagement:
                                _tableController.Run();
                                break;
                            case MainMenuOption.MenuManagement:
                                _menuController.Run();
                                break;
                            case MainMenuOption.ReservationManagement:
                                _reservationController.Run();
                                break;
                            case MainMenuOption.OrderManagement:
                                _orderController.Run();
                                break;
                            case MainMenuOption.PaymentManagement:
                                _billController.Run();
                                break;
                            case MainMenuOption.StatisticsAndReports:
                                if (_statisticsController != null) _statisticsController.Run();
                                else _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                                break;
                            case MainMenuOption.EmployeeManagement:
                                if (_employeeController != null) _employeeController.Run();
                                else _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                                break;
                            case MainMenuOption.Exit:
                                exit = true;
                                break;
                            default:
                                _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                                break;
                        }
                    }
                    else
                    {
                        _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    _outputHandler.DisplayError($"An error occurred: {ex.Message}");
                }

                if (!exit)
                {
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void DisplayMainMenu()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("RESTAURANT MANAGEMENT SYSTEM");
            System.Console.WriteLine("1. Customer management");
            System.Console.WriteLine("2. Table management");
            System.Console.WriteLine("3. Menu management");
            System.Console.WriteLine("4. Reservation management");
            System.Console.WriteLine("5. Order management");
            System.Console.WriteLine("6. Payment management");
            if (_statisticsController != null)
            {
                System.Console.WriteLine("7. Statistics and reports");
            }
            if (_employeeController != null)
            {
                System.Console.WriteLine("8. Employee management");
            }
            System.Console.WriteLine("0. Exit");
            System.Console.WriteLine();
        }
    }
}
