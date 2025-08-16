using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller for managing customer information
    /// </summary>
    internal class CustomerController
    {
        private readonly ICustomerService _customerService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;

        private enum CustomerMenuOption
        {
            GoBack = 0,
            AddNewCustomer = 1,
            ViewCustomerList = 2,
            SearchCustomers = 3,
            UpdateCustomerInformation = 4,
            AddLoyaltyPoints = 5
        }

        public CustomerController(
            ICustomerService customerService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler)
        {
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            _inputHandler = inputHandler ?? throw new ArgumentNullException(nameof(inputHandler));
            _outputHandler = outputHandler ?? throw new ArgumentNullException(nameof(outputHandler));
        }

        public void Run()
        {
            bool exit = false;

            while (!exit)
            {
                try
                {
                    DisplayCustomerMenu();
                    string choiceInput = _inputHandler.GetMenuChoice("Please select a function: ");

                    if (Enum.TryParse(choiceInput, out CustomerMenuOption choice))
                    {
                        switch (choice)
                        {
                            case CustomerMenuOption.AddNewCustomer:
                                AddCustomer();
                                break;
                            case CustomerMenuOption.ViewCustomerList:
                                ViewAllCustomers();
                                break;
                            case CustomerMenuOption.SearchCustomers:
                                SearchCustomers();
                                break;
                            case CustomerMenuOption.UpdateCustomerInformation:
                                UpdateCustomer();
                                break;
                            case CustomerMenuOption.AddLoyaltyPoints:
                                AddLoyaltyPoints();
                                break;
                            case CustomerMenuOption.GoBack:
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
                    _inputHandler.WaitForKeyPress();
                }

                if (!exit)
                {
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void DisplayCustomerMenu()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("CUSTOMER MANAGEMENT");
            System.Console.WriteLine("1. Add new customer");
            System.Console.WriteLine("2. View customer list");
            System.Console.WriteLine("3. Search customers");
            System.Console.WriteLine("4. Update customer information");
            System.Console.WriteLine("5. Add loyalty points");
            System.Console.WriteLine("0. Go back");
            System.Console.WriteLine();
        }

        /// <summary>
        /// 
        /// </summary>
        private void AddCustomer()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ADD NEW CUSTOMER");

            string name = _inputHandler.GetValidInput("Customer name: ", "Name");

            // Check for valid and non-duplicate phone number
            string phoneNumber;
            bool isValidPhone = false;
            do
            {
                phoneNumber = _inputHandler.GetValidInput("Phone number: ", "Phone number");

                // Check if phone number already exists
                var existingCustomer = _customerService.GetCustomerByPhone(phoneNumber);
                if (existingCustomer != null)
                {
                    _outputHandler.DisplayMessage($"Phone number {phoneNumber} is already registered for customer {existingCustomer.Name}");
                }
                else
                {
                    isValidPhone = true;
                }
            } while (!isValidPhone);

            string email = _inputHandler.GetMenuChoice("Email (optional): ");

            string address = _inputHandler.GetMenuChoice("Address (optional): ");

            DateTime? birthDate = null;
            string birthDateStr = _inputHandler.GetMenuChoice("Birth date (format DD/MM/YYYY, optional): ");
            if (!string.IsNullOrWhiteSpace(birthDateStr))
            {
                if (DateTime.TryParseExact(birthDateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    birthDate = parsedDate;
                }
                else
                {
                    _outputHandler.DisplayMessage("Invalid date format. Skipping this information.");
                }
            }

            // Create new customer object
            Customer customer = new Customer(name, phoneNumber)
            {
                Email = email,
                Address = address,
                BirthDate = birthDate
            };

            // Save customer
            _customerService.CreateCustomer(customer);
            _outputHandler.DisplayMessage($"Successfully added customer: {customer.Name}");
        }

        private void ViewAllCustomers()
        {
            _outputHandler.ClearAndReset();
            var customers = _customerService.GetAllCustomers();

            if (customers.Count == 0)
            {
                _outputHandler.DisplayMessage("No customers found in the system.");
                return;
            }

            _outputHandler.DisplayHeader($"CUSTOMER LIST (Total: {customers.Count})");
            DisplayCustomerTable(customers);
        }

        private void SearchCustomers()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("SEARCH CUSTOMER");
            string searchTerm = _inputHandler.GetValidInput("Enter name or phone number to search: ", "Search keyword");

            var customers = _customerService.SearchCustomers(searchTerm);

            // If not found by name, try searching by phone number
            if (!customers.Any() && searchTerm.Length >= 3)
            {
                var customer = _customerService.GetCustomerByPhone(searchTerm);
                if (customer != null)
                {
                    customers.Add(customer);
                }
            }

            if (customers.Count == 0)
            {
                _outputHandler.DisplayMessage($"No customer found matching keyword: {searchTerm}");
                return;
            }

            _outputHandler.DisplayHeader($"SEARCH RESULTS ({customers.Count} customers)");
            DisplayCustomerTable(customers);
        }

        private void UpdateCustomer()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("UPDATE CUSTOMER INFORMATION");

            // Find customer to update
            string searchTerm = _inputHandler.GetValidInput("Enter customer name or phone number: ", "Search keyword");
            var customers = _customerService.SearchCustomers(searchTerm);

            if (searchTerm.Length >= 3)
            {
                var customer = _customerService.GetCustomerByPhone(searchTerm);
                if (customer != null && !customers.Contains(customer))
                {
                    customers.Add(customer);
                }
            }

            if (customers.Count == 0)
            {
                _outputHandler.DisplayMessage($"No customer found matching keyword: {searchTerm}");
                return;
            }

            // Display found customers
            _outputHandler.DisplayHeader($"SEARCH RESULTS ({customers.Count} customers)");
            DisplayCustomerTable(customers);

            // Select customer to update
            string customerId = _inputHandler.GetValidInput("Enter customer ID to update: ", "Customer ID");
            var customer1 = _customerService.GetCustomerById(customerId);

            if (customer1 == null)
            {
                _outputHandler.DisplayMessage("Invalid customer ID.");
                return;
            }

            _outputHandler.DisplayHeader($"UPDATE INFORMATION: {customer1.Name}");

            // Enter updated information
            System.Console.WriteLine($"Current name: {customer1.Name}");
            string name = _inputHandler.GetMenuChoice("New name (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(name))
            {
                customer1.Name = name;
            }

            System.Console.WriteLine($"Current email: {customer1.Email}");
            string email = _inputHandler.GetMenuChoice("New email (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(email))
            {
                customer1.Email = email;
            }

            System.Console.WriteLine($"Current address: {customer1.Address}");
            string address = _inputHandler.GetMenuChoice("New address (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(address))
            {
                customer1.Address = address;
            }

            System.Console.WriteLine($"Current birth date: {customer1.BirthDate?.ToString("dd/MM/yyyy") ?? "Not set"}");
            string birthDateStr = _inputHandler.GetMenuChoice("New birth date (format DD/MM/YYYY, leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(birthDateStr))
            {
                if (DateTime.TryParseExact(birthDateStr, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime parsedDate))
                {
                    customer1.BirthDate = parsedDate;
                }
                else
                {
                    _outputHandler.DisplayMessage("Invalid date format. No changes made to this information.");
                }
            }

            // Update customer
            _customerService.UpdateCustomer(customer1);
            _outputHandler.DisplayMessage($"Successfully updated customer information: {customer1.Name}");
        }

        private void AddLoyaltyPoints()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ADD LOYALTY POINTS");

            // Find customer
            string searchTerm = _inputHandler.GetValidInput("Enter customer name or phone number: ", "Search keyword");
            var customers = _customerService.SearchCustomers(searchTerm);

            if (searchTerm.Length >= 3)
            {
                var customer = _customerService.GetCustomerByPhone(searchTerm);
                if (customer != null && !customers.Contains(customer))
                {
                    customers.Add(customer);
                }
            }

            if (customers.Count == 0)
            {
                _outputHandler.DisplayMessage($"No customer found matching keyword: {searchTerm}");
                return;
            }

            // Display found customers
            _outputHandler.DisplayHeader($"SEARCH RESULTS ({customers.Count} customers)");
            DisplayCustomerTable(customers);

            // Select customer to add points
            string customerId = _inputHandler.GetValidInput("Enter customer ID to add points: ", "Customer ID");
            var customer1 = _customerService.GetCustomerById(customerId);

            if (customer1 == null)
            {
                _outputHandler.DisplayMessage("Invalid customer ID.");
                return;
            }

            System.Console.WriteLine($"Customer: {customer1.Name}");
            System.Console.WriteLine($"Current loyalty points: {customer1.LoyaltyPoints}");

            string pointsStr = _inputHandler.GetValidInput("Points to add: ", "Points");
            if (int.TryParse(pointsStr, out int points) && points > 0)
            {
                _customerService.AddLoyaltyPoints(customer1.Id, points);
                _outputHandler.DisplayMessage($"Successfully added {points} points to customer {customer1.Name}");
                System.Console.WriteLine($"Total loyalty points now: {customer1.LoyaltyPoints + points}");
            }
            else
            {
                _outputHandler.DisplayMessage("Invalid points value.");
            }
        }

        private void DisplayCustomerTable(System.Collections.Generic.List<Customer> customers)
        {
            System.Console.WriteLine(new string('-', 100));
            System.Console.WriteLine($"{"ID",-10} | {"Name",-25} | {"Phone",-15} | {"Email",-20} | {"Loyalty Points",-5}");
            System.Console.WriteLine(new string('-', 100));

            foreach (var customer in customers)
            {
                // Display first 8 characters of ID for brevity
                string shortId = customer.Id.Length > 8 ? customer.Id.Substring(0, 8) : customer.Id;
                System.Console.WriteLine($"{shortId,-10} | {customer.Name,-25} | {customer.PhoneNumber,-15} | {(customer.Email ?? ""),-20} | {customer.LoyaltyPoints,-5}");
            }

            System.Console.WriteLine(new string('-', 100));
        }
    }
}
