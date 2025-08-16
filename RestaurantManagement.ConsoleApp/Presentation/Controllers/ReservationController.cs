using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller for managing table reservations
    /// </summary>
    internal class ReservationController
    {
        private readonly IReservationService _reservationService;
        private readonly ICustomerService _customerService;
        private readonly ITableService _tableService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;

        private enum ReservationMenuOption
        {
            GoBack = 0,
            CreateReservation = 1,
            ViewAllReservations = 2,
            FindReservation = 3,
            ManageReservationStatus = 4,
            ViewAvailableTables = 5
        }

        public ReservationController(
            IReservationService reservationService,
            ICustomerService customerService,
            ITableService tableService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler)
        {
            _reservationService = reservationService ?? throw new ArgumentNullException(nameof(reservationService));
            _customerService = customerService ?? throw new ArgumentNullException(nameof(customerService));
            _tableService = tableService ?? throw new ArgumentNullException(nameof(tableService));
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
                    DisplayReservationMenu();
                    string choiceInput = _inputHandler.GetMenuChoice("Please select a function: ");

                    if (Enum.TryParse(choiceInput, out ReservationMenuOption choice))
                    {
                        switch (choice)
                        {
                            case ReservationMenuOption.CreateReservation:
                                CreateReservation();
                                break;
                            case ReservationMenuOption.ViewAllReservations:
                                ViewAllReservations();
                                break;
                            case ReservationMenuOption.FindReservation:
                                FindReservation();
                                break;
                            case ReservationMenuOption.ManageReservationStatus:
                                ManageReservationStatus();
                                break;
                            case ReservationMenuOption.ViewAvailableTables:
                                ViewAvailableTables();
                                break;
                            case ReservationMenuOption.GoBack:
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

        private void DisplayReservationMenu()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("RESERVATION MANAGEMENT");
            System.Console.WriteLine("1. Make new reservation");
            System.Console.WriteLine("2. View all reservations");
            System.Console.WriteLine("3. Search reservations");
            System.Console.WriteLine("4. Manage reservation status");
            System.Console.WriteLine("5. View available tables by time");
            System.Console.WriteLine("0. Go back");
            System.Console.WriteLine();
        }

        private void CreateReservation()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("CREATE NEW RESERVATION");

            // Find customer
            Customer customer = FindOrCreateCustomer();
            if (customer == null)
                return;

            // Enter reservation information
            _outputHandler.DisplayHeader($"RESERVATION FOR CUSTOMER: {customer.Name}");
            
            // Enter reservation time
            DateTime reservationTime;
            while (true)
            {
                string dateStr = _inputHandler.GetValidInput("Reservation date (dd/MM/yyyy): ", "Reservation date");
                string timeStr = _inputHandler.GetValidInput("Reservation time (HH:mm): ", "Reservation time");
                
                try
                {
                    DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);
                    DateTime time = DateTime.ParseExact(timeStr, "HH:mm", null);
                    
                    reservationTime = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    
                    if (reservationTime < DateTime.Now)
                    {
                        _outputHandler.DisplayMessage("Reservation time must be in the future.");
                        continue;
                    }
                    
                    break;
                }
                catch
                {
                    _outputHandler.DisplayMessage("Invalid date/time format. Please try again.");
                }
            }
            
            // Enter number of guests
            int guestCount;
            string guestCountStr = _inputHandler.GetValidInput("Number of guests: ", "Number of guests");
            if (!int.TryParse(guestCountStr, out guestCount) || guestCount <= 0)
            {
                _outputHandler.DisplayMessage("Invalid number of guests.");
                return;
            }
            
            // Show available tables
            var availableTables = _reservationService.GetAvailableTables(reservationTime, guestCount);
            if (availableTables.Count == 0)
            {
                _outputHandler.DisplayMessage($"No suitable tables for {guestCount} guests at {reservationTime:dd/MM/yyyy HH:mm}.");
                return;
            }
            
            _outputHandler.DisplayHeader("AVAILABLE TABLES");
            DisplayTableList(availableTables);
            
            // Select table
            string tableId = _inputHandler.GetValidInput("Enter table ID to reserve: ", "Table ID");
            var selectedTable = availableTables.FirstOrDefault(t => t.Id == tableId);
            
            if (selectedTable == null)
            {
                _outputHandler.DisplayMessage("Invalid table or not available.");
                return;
            }
            
            // Special requests
            string specialRequests = _inputHandler.GetMenuChoice("Special requests (optional): ");
            
            try
            {
                // Create reservation
                var reservation = _reservationService.CreateReservation(customer.Id, selectedTable.Id, reservationTime, guestCount);
                
                // Update special requests
                if (!string.IsNullOrWhiteSpace(specialRequests))
                {
                    reservation.SpecialRequests = specialRequests;
                    _reservationService.UpdateReservation(reservation);
                }
                
                // Confirm reservation
                _reservationService.ConfirmReservation(reservation.Id);
                
                _outputHandler.DisplayMessage($"Successfully reserved for {customer.Name} at {reservationTime:dd/MM/yyyy HH:mm}");
                System.Console.WriteLine($"Reservation ID: {reservation.Id}");
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to make reservation: {ex.Message}");
            }
        }

        private Customer FindOrCreateCustomer()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("FIND CUSTOMER");
            System.Console.WriteLine("1. Search by name");
            System.Console.WriteLine("2. Search by phone number");
            System.Console.WriteLine("3. Create new customer");
            System.Console.WriteLine("0. Cancel");
            
            string choice = _inputHandler.GetMenuChoice("Your choice: ");
            
            switch (choice)
            {
                case "1":
                    return FindCustomerByName();
                case "2":
                    return FindCustomerByPhone();
                case "3":
                    return CreateNewCustomer();
                case "0":
                    return null;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return null;
            }
        }

        private Customer FindCustomerByName()
        {
            string name = _inputHandler.GetValidInput("Enter customer name: ", "Customer name");
            var customers = _customerService.SearchCustomers(name);
            
            if (customers.Count == 0)
            {
                _outputHandler.DisplayMessage($"No customers found with name '{name}'");
                return null;
            }
            
            return SelectCustomerFromList(customers);
        }

        private Customer FindCustomerByPhone()
        {
            string phone = _inputHandler.GetValidInput("Enter customer phone number: ", "Phone number");
            var customer = _customerService.GetCustomerByPhone(phone);
            
            if (customer == null)
            {
                _outputHandler.DisplayMessage($"No customer found with phone number '{phone}'");
                
                // Ask to create new customer
                string choice = _inputHandler.GetMenuChoice("Create a new customer with this phone number? (y/n): ");
                if (choice.ToLower() == "y")
                {
                    return CreateNewCustomer(phone);
                }
                
                return null;
            }
            
            _outputHandler.DisplayMessage($"Found customer: {customer.Name}");
            return customer;
        }

        private Customer CreateNewCustomer(string phone = null)
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("CREATE NEW CUSTOMER");
            
            string name = _inputHandler.GetValidInput("Customer name: ", "Customer name");
            
            string phoneNumber;
            if (phone != null)
            {
                phoneNumber = phone;
            }
            else
            {
                phoneNumber = _inputHandler.GetValidInput("Phone number: ", "Phone number");
                
                // Check if phone already exists
                var existingCustomer = _customerService.GetCustomerByPhone(phoneNumber);
                if (existingCustomer != null)
                {
                    _outputHandler.DisplayMessage($"This phone number is already registered to {existingCustomer.Name}");
                    return existingCustomer;
                }
            }
            
            string email = _inputHandler.GetMenuChoice("Email (optional): ");
            
            // Create new customer
            Customer customer = new Customer(name, phoneNumber);
            customer.Email = email;
            
            _customerService.CreateCustomer(customer);
            _outputHandler.DisplayMessage($"Created new customer: {customer.Name}");
            
            return customer;
        }

        private Customer SelectCustomerFromList(List<Customer> customers)
        {
            _outputHandler.DisplayHeader($"CUSTOMER LIST ({customers.Count})");
            
            System.Console.WriteLine(new string('-', 80));
            System.Console.WriteLine($"{"No.",-5} | {"ID",-10} | {"Name",-25} | {"Phone",-15} | {"Email",-20}");
            System.Console.WriteLine(new string('-', 80));
            
            for (int i = 0; i < customers.Count; i++)
            {
                var customer = customers[i];
                string shortId = customer.Id.Length > 8 ? customer.Id.Substring(0, 8) : customer.Id;
                System.Console.WriteLine($"{i + 1,-5} | {shortId,-10} | {customer.Name,-25} | {customer.PhoneNumber,-15} | {(customer.Email ?? ""),-20}");
            }
            
            System.Console.WriteLine(new string('-', 80));
            
            string selection = _inputHandler.GetValidInput("Select customer (enter No.): ", "No.");
            if (int.TryParse(selection, out int index) && index >= 1 && index <= customers.Count)
            {
                return customers[index - 1];
            }
            
            _outputHandler.DisplayMessage("Invalid selection.");
            return null;
        }

        private void ViewAllReservations()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("RESERVATION LIST");
            
            System.Console.WriteLine("1. View all");
            System.Console.WriteLine("2. View by date");
            
            string choice = _inputHandler.GetMenuChoice("Your choice: ");
            
            List<Reservation> reservations;
            
            switch (choice)
            {
                case "1":
                    reservations = _reservationService.GetAllReservations();
                    break;
                case "2":
                    string dateStr = _inputHandler.GetValidInput("Enter date (dd/MM/yyyy): ", "Date");
                    
                    try
                    {
                        DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);
                        reservations = _reservationService.GetReservationsByDate(date);
                    }
                    catch
                    {
                        _outputHandler.DisplayMessage("Invalid date format.");
                        return;
                    }
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }
            
            if (reservations.Count == 0)
            {
                _outputHandler.DisplayMessage("No reservations found.");
                return;
            }
            
            DisplayReservationList(reservations);
        }

        private void FindReservation()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("SEARCH RESERVATIONS");
            
            System.Console.WriteLine("1. Search by reservation ID");
            System.Console.WriteLine("2. Search by customer");
            System.Console.WriteLine("3. Search by table");
            
            string choice = _inputHandler.GetMenuChoice("Your choice: ");
            
            List<Reservation> reservations = new List<Reservation>();
            
            switch (choice)
            {
                case "1":
                    string id = _inputHandler.GetValidInput("Enter reservation ID: ", "Reservation ID");
                    var reservation = _reservationService.GetReservationById(id);
                    if (reservation != null)
                    {
                        reservations.Add(reservation);
                    }
                    break;
                case "2":
                    // Find customer
                    Customer customer = FindOrCreateCustomer();
                    if (customer != null)
                    {
                        reservations = _reservationService.GetReservationsByCustomer(customer.Id);
                    }
                    break;
                case "3":
                    // Display list of tables
                    var tables = _tableService.GetAllTables();
                    if (tables.Count == 0)
                    {
                        _outputHandler.DisplayMessage("No tables in the system.");
                        return;
                    }
                    
                    DisplayTableList(tables);
                    
                    string tableId = _inputHandler.GetValidInput("Enter table ID: ", "Table ID");
                    reservations = _reservationService.GetReservationsByTable(tableId);
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }
            
            if (reservations.Count == 0)
            {
                _outputHandler.DisplayMessage("No reservations found.");
                return;
            }
            
            DisplayReservationList(reservations);
        }

        private void ManageReservationStatus()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("MANAGE RESERVATION STATUS");
            
            // Display list of reservations
            var reservations = _reservationService.GetAllReservations();
            if (reservations.Count == 0)
            {
                _outputHandler.DisplayMessage("No reservations found.");
                return;
            }
            
            DisplayReservationList(reservations);
            
            // Select reservation to manage
            string reservationId = _inputHandler.GetValidInput("Enter reservation ID to manage: ", "Reservation ID");
            var reservation = _reservationService.GetReservationById(reservationId);
            
            if (reservation == null)
            {
                _outputHandler.DisplayMessage("Reservation not found.");
                return;
            }
            
            _outputHandler.DisplayHeader($"MANAGE RESERVATION STATUS: {reservation.Id}");
            System.Console.WriteLine($"Customer: {_customerService.GetCustomerById(reservation.CustomerId)?.Name ?? "Unknown"}");
            System.Console.WriteLine($"Table: {_tableService.GetTableById(reservation.TableId)?.Number ?? 0}");
            System.Console.WriteLine($"Time: {reservation.ReservationTime:dd/MM/yyyy HH:mm}");
            System.Console.WriteLine($"Guests: {reservation.GuestCount}");
            System.Console.WriteLine($"Current status: {reservation.Status}");
            
            System.Console.WriteLine("\nSelect an action:");
            System.Console.WriteLine("1. Confirm reservation");
            System.Console.WriteLine("2. Check-in");
            System.Console.WriteLine("3. Complete reservation");
            System.Console.WriteLine("4. Cancel reservation");
            System.Console.WriteLine("0. Go back");
            
            string choice = _inputHandler.GetMenuChoice("Your choice: ");
            
            try
            {
                switch (choice)
                {
                    case "1":
                        _reservationService.ConfirmReservation(reservation.Id);
                        _outputHandler.DisplayMessage("Reservation confirmed successfully.");
                        break;
                    case "2":
                        _reservationService.CheckInReservation(reservation.Id);
                        _outputHandler.DisplayMessage("Check-in successful.");
                        break;
                    case "3":
                        _reservationService.CompleteReservation(reservation.Id);
                        _outputHandler.DisplayMessage("Reservation completed.");
                        break;
                    case "4":
                        _reservationService.CancelReservation(reservation.Id);
                        _outputHandler.DisplayMessage("Reservation cancelled.");
                        break;
                    case "0":
                        break;
                    default:
                        _outputHandler.DisplayMessage("Invalid choice.");
                        break;
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to change status: {ex.Message}");
            }
        }

        private void ViewAvailableTables()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("VIEW AVAILABLE TABLES BY TIME");
            
            // Enter time
            DateTime dateTime;
            while (true)
            {
                string dateStr = _inputHandler.GetValidInput("Date (dd/MM/yyyy): ", "Date");
                string timeStr = _inputHandler.GetValidInput("Time (HH:mm): ", "Time");
                
                try
                {
                    DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);
                    DateTime time = DateTime.ParseExact(timeStr, "HH:mm", null);
                    
                    dateTime = new DateTime(date.Year, date.Month, date.Day, time.Hour, time.Minute, 0);
                    break;
                }
                catch
                {
                    _outputHandler.DisplayMessage("Invalid date/time format. Please try again.");
                }
            }
            
            // Enter number of guests (optional)
            int guestCount;
            string guestCountStr = _inputHandler.GetMenuChoice("Number of guests (leave blank if not specified): ");
            if (string.IsNullOrWhiteSpace(guestCountStr))
            {
                guestCount = 1; // Default to 1 guest
            }
            else if (!int.TryParse(guestCountStr, out guestCount) || guestCount <= 0)
            {
                _outputHandler.DisplayMessage("Invalid number of guests. Defaulting to 1.");
                guestCount = 1;
            }
            
            // Get available tables
            var availableTables = _reservationService.GetAvailableTables(dateTime, guestCount);
            
            if (availableTables.Count == 0)
            {
                _outputHandler.DisplayMessage($"No available tables for {guestCount} guests at {dateTime:dd/MM/yyyy HH:mm}");
                return;
            }
            
            _outputHandler.DisplayHeader($"AVAILABLE TABLES FOR {guestCount} GUEST(S) AT {dateTime:dd/MM/yyyy HH:mm}");
            DisplayTableList(availableTables);
        }

        private void DisplayReservationList(List<Reservation> reservations)
        {
            System.Console.WriteLine(new string('-', 110));
            System.Console.WriteLine($"{"ID",-10} | {"Customer",-25} | {"Table",-5} | {"Time",-16} | {"Guests",-8} | {"Status",-12} | {"Check-in",-12}");
            System.Console.WriteLine(new string('-', 110));
            
            foreach (var reservation in reservations.OrderBy(r => r.ReservationTime))
            {
                string shortId = reservation.Id.Length > 8 ? reservation.Id.Substring(0, 8) : reservation.Id;
                string customerName = _customerService.GetCustomerById(reservation.CustomerId)?.Name ?? "Unknown";
                int tableNumber = _tableService.GetTableById(reservation.TableId)?.Number ?? 0;
                string checkInTime = reservation.CheckInTime.HasValue ? reservation.CheckInTime.Value.ToString("HH:mm") : "-";
                
                System.Console.WriteLine($"{shortId,-10} | {customerName,-25} | {tableNumber,-5} | {reservation.ReservationTime:dd/MM/yyyy HH:mm,-16} | {reservation.GuestCount,-8} | {reservation.Status,-12} | {checkInTime,-12}");
            }
            
            System.Console.WriteLine(new string('-', 110));
        }

        private void DisplayTableList(List<Table> tables)
        {
            System.Console.WriteLine(new string('-', 80));
            System.Console.WriteLine($"{"ID",-10} | {"Number",-6} | {"Capacity",-10} | {"Status",-12} | {"Location",-20} | {"Active",-8}");
            System.Console.WriteLine(new string('-', 80));
            
            foreach (var table in tables)
            {
                string shortId = table.Id.Length > 8 ? table.Id.Substring(0, 8) : table.Id;
                string activeStatus = table.IsActive ? "Yes" : "No";
                System.Console.WriteLine($"{shortId,-10} | {table.Number,-6} | {table.Capacity,-10} | {table.Status,-12} | {table.Location,-20} | {activeStatus,-8}");
            }
            
            System.Console.WriteLine(new string('-', 80));
        }
    }
}
