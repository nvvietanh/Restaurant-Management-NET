using RestaurantManagement.ConsoleApp.Business.Factories;
using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Business.Validators;
using RestaurantManagement.ConsoleApp.Model;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Provides functionality to manage employee-related operations, including adding, searching, and displaying
    /// employees.
    /// </summary>
    /// <remarks>The <see cref="EmployeeController"/> class serves as the main entry point for managing
    /// employee data in a console-based application. It interacts with various services and handlers to process user
    /// input, validate data, and perform operations such as adding employees, searching employees by type or name, and
    /// displaying all employees.</remarks>
    internal class EmployeeController
    {
        private readonly IEmployeeService _employeeService;
        private readonly IEmployeeValidator _validator;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;
        private readonly IEmployeeFactory _employeeFactory;

        public EmployeeController(
            IEmployeeService employeeService, 
            IEmployeeValidator validator, 
            IConsoleInputHandler inputHandler, 
            IConsoleOutputHandler outputHandler,
            IEmployeeFactory employeeFactory)
        {
            // Protect from NullReferenceException
            _employeeService = employeeService ?? throw new ArgumentNullException(nameof(employeeService));
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
            _inputHandler = inputHandler ?? throw new ArgumentNullException(nameof(inputHandler));
            _outputHandler = outputHandler ?? throw new ArgumentNullException(nameof(outputHandler));
            _employeeFactory = employeeFactory ?? throw new ArgumentNullException(nameof(employeeFactory));
        }

        private enum EmployeeMenuOption
        {
            InputEmployeeData = 1,
            DisplayAllEmployees = 2,
            SearchEmployee = 3,
            GenerateAndDisplayEmployeeReport = 4,
            Exit = 5
        }

        /// <summary>
        /// Runs the main application loop, displaying a menu and handling user input to perform various operations.
        /// </summary>
        public void Run()
        {
            try
            {
                bool exit = false;
                while (!exit)
                {
                    try
                    {
                        _outputHandler.DisplayMenu();
                        string choiceInput = _inputHandler.GetMenuChoice("");

                        if (Enum.TryParse(choiceInput, out EmployeeMenuOption choice))
                        {
                            switch (choice)
                            {
                                case EmployeeMenuOption.InputEmployeeData:
                                    InputEmployeeData();
                                    break;
                                case EmployeeMenuOption.DisplayAllEmployees:
                                    DisplayAllEmployees();
                                    break;
                                case EmployeeMenuOption.SearchEmployee:
                                    SearchEmployee();
                                    break;
                                case EmployeeMenuOption.GenerateAndDisplayEmployeeReport:
                                    GenerateAndDisplayEmployeeReport();
                                    break;
                                case EmployeeMenuOption.Exit:
                                    exit = true;
                                    break;
                                default:
                                    _outputHandler.DisplayMessage("Invalid choice. Please try again.");
                                    break;
                            }
                        }
                        else
                        {
                            _outputHandler.DisplayMessage("Invalid choice. Please try again.");
                        }

                        if (!exit)
                        {
                            _inputHandler.WaitForKeyPress();
                        }
                    }
                    catch (Exception ex)
                    {
                        _outputHandler.DisplayError($"An error occurred: {ex.Message}");
                        _inputHandler.WaitForKeyPress();
                    }
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Error: {ex.Message}");
                _inputHandler.WaitForKeyPress();
            }
        }

        /// <summary>
        /// Collects and processes input data to create and add a new employee to the system.
        /// Uses the factory pattern to create appropriate employee types.
        /// </summary>
        private void InputEmployeeData()
        {
            try
            {
                _outputHandler.DisplayEmployeeTypeMenu();
                string typeChoice = _inputHandler.GetMenuChoice("");
                
                // Validate employee type choice using factory
                if (!_employeeFactory.GetAvailableTypes().Contains(typeChoice))
                {
                    _outputHandler.DisplayMessage("Invalid employee type selection.");
                    return;
                }

                // Get common employee details
                string ssn = _inputHandler.GetValidInput("Enter SSN: ", "SSN");
                string firstName = _inputHandler.GetValidInput("Enter First Name: ", "First Name");
                string lastName = _inputHandler.GetValidInput("Enter Last Name: ", "Last Name");                
                DateTime birthDate = _inputHandler.GetValidBirthDate();
                string phone = _inputHandler.GetValidPhone();
                string email = _inputHandler.GetValidEmail();

                try
                {
                    // Create employee using factory
                    Employee employee = _employeeFactory.CreateEmployee(typeChoice, ssn, firstName, lastName);
                    
                    if (employee != null)
                    {
                        employee.BirthDate = birthDate;
                        employee.Phone = phone;
                        employee.Email = email;
                        
                        _employeeService.AddEmployee(employee);
                        _outputHandler.DisplayMessage("Employee added successfully!");
                    }
                }
                catch (ArgumentException ex)
                {
                    _outputHandler.DisplayError($"Validation error: {ex.Message}");
                }
                catch (Exception ex)
                {
                    _outputHandler.DisplayError($"Error creating employee: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Error adding employee: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays a list of all employees retrieved from the employee service.
        /// </summary>
        /// <remarks>This method retrieves all employees using the employee service and displays them
        /// using the output handler. If an error occurs during the process, an error message is displayed
        /// instead.</remarks>
        private void DisplayAllEmployees()
        {
            try
            {
                var employees = _employeeService.GetAllEmployees();
                _outputHandler.DisplayAllEmployees(employees);
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Error displaying employees: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays a menu for searching employees and processes the user's selection.
        /// </summary>
        /// <remarks>This method checks if there are any employees available before displaying the search
        /// menu. If no employees are found, a message is displayed, and the method exits.  The user can choose to
        /// search employees by type or by name, and the corresponding action is performed.</remarks>
        private void SearchEmployee()
        {
            // Check if there are any employees to search
            if (_employeeService.GetEmployeeCount() == 0)
            {
                _outputHandler.DisplayHeader("Search Employee");
                _outputHandler.DisplayMessage("No employees found.");
                return;
            }
            
            _outputHandler.DisplaySearchMenu();
            string choice = _inputHandler.GetMenuChoice("");

            // Process user's choice for searching employees
            switch (choice)
            {
                case "1":
                    SearchEmployeesByType();
                    break;
                case "2":
                    SearchEmployeesByName();
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    break;
            }
        }

        /// <summary>
        /// Allows the user to search for employees based on their employment type (Salaried or Hourly).
        /// </summary>
        /// <remarks>This method displays a menu for the user to select an employee type, retrieves the
        /// corresponding employees from the system, and displays the results in a formatted table. If the user provides
        /// an invalid input, an error message is displayed, and the operation is aborted.</remarks>
        private void SearchEmployeesByType()
        {
            try
            {
                // Display the search by type menu
                _outputHandler.DisplaySearchByTypeMenu();
                string choice = _inputHandler.GetMenuChoice("");
                
                Type searchType;
                string typeName;

                // Determine the type of employee based on user input
                if (choice == "1" || choice.ToLower() == "salaried")
                {
                    searchType = typeof(SalariedEmployee);
                    typeName = "Salaried";
                }
                else if (choice == "2" || choice.ToLower() == "hourly")
                {
                    searchType = typeof(HourlyEmployee);
                    typeName = "Hourly";
                }
                else
                {
                    _outputHandler.DisplayMessage("Invalid choice. Please enter 1, 2, 'Salaried', or 'Hourly'.");
                    return;
                }

                // Search for employees of the specified type
                var filteredEmployees = _employeeService.SearchByType(searchType);
                _outputHandler.DisplayEmployeesByTypeTable(filteredEmployees, typeName);
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Error searching employees by type: {ex.Message}");
            }
        }

        /// <summary>
        /// Searches for employees by their first or last name and displays the results.
        /// </summary>
        /// <remarks>This method prompts the user to enter a name, performs a search for employees
        /// matching the provided name, and displays the results in a formatted table. If the input is invalid or empty,
        /// the method informs the user and terminates the operation.</remarks>
        private void SearchEmployeesByName()
        {
            try
            {
                // Display the search by name header and prompt for input
                _outputHandler.DisplayHeader("Search Employee by Name");
                System.Console.Write("Enter employee name (First or Last name): ");
                string searchName = _inputHandler.GetMenuChoice("");

                // Validate the input name
                if (string.IsNullOrEmpty(searchName))
                {
                    System.Console.WriteLine("Please enter a valid name.");
                    return;
                }

                // Perform the search for employees by name
                var foundEmployees = _employeeService.SearchByName(searchName);
                _outputHandler.DisplaySearchResultsTable(foundEmployees, searchName);
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Error searching employees by name: {ex.Message}");
            }
        }

        /// <summary>
        /// Generates and displays a comprehensive employee report.
        /// </summary>
        /// <remarks>This method requests a report from the employee service and then displays it
        /// using the output handler. The report includes employee statistics and detailed information.
        /// If an error occurs during report generation, an error message is displayed.</remarks>
        private void GenerateAndDisplayEmployeeReport()
        {
            try
            {
                // Check if there are any employees in the system
                if (_employeeService.GetEmployeeCount() == 0)
                {
                    _outputHandler.DisplayHeader("Employee Report");
                    _outputHandler.DisplayMessage("No employees found in the system to generate a report.");
                    return;
                }
                
                // Generate and display the employee report
                string report = _employeeService.GenerateEmployeeReport();
                _outputHandler.DisplayEmployeeReport(report);
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Error generating employee report: {ex.Message}");
            }
        }
    }
}

