using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller for table management
    /// </summary>
    internal class TableController
    {
        private readonly ITableService _tableService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;

        public TableController(
            ITableService tableService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler)
        {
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
                    DisplayTableMenu();
                    string choice = _inputHandler.GetMenuChoice("Please choose a function: ");

                    switch (choice)
                    {
                        case "1":
                            ViewAllTables();
                            break;
                        case "2":
                            AddTable();
                            break;
                        case "3":
                            UpdateTable();
                            break;
                        case "4":
                            ChangeTableStatus();
                            break;
                        case "5":
                            ViewTablesByStatus();
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            _outputHandler.DisplayMessage("Invalid choice. Please try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    _outputHandler.DisplayError($"Error occurred: {ex.Message}");
                }

                if (!exit)
                {
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void DisplayTableMenu()
        {
            System.Console.Clear();
            _outputHandler.DisplayHeader("TABLE MANAGEMENT");
            System.Console.WriteLine("1. View all tables");
            System.Console.WriteLine("2. Add new table");
            System.Console.WriteLine("3. Update table information");
            System.Console.WriteLine("4. Change table status");
            System.Console.WriteLine("5. View tables by status");
            System.Console.WriteLine("0. Go back");
            System.Console.WriteLine();
        }

        private void ViewAllTables()
        {
            var tables = _tableService.GetAllTables();
            
            if (tables.Count == 0)
            {
                _outputHandler.DisplayMessage("No table found.");
                return;
            }

            _outputHandler.DisplayHeader($"Table list (Total: {tables.Count})");
            DisplayTableList(tables);
        }

        private void AddTable()
        {
            _outputHandler.DisplayHeader("ADD NEW TABLE");

            int tableNumber;
            string tableNumberStr = _inputHandler.GetValidInput("Table number: ", "Table number");
            if (!int.TryParse(tableNumberStr, out tableNumber) || tableNumber <= 0)
            {
                _outputHandler.DisplayMessage("Table number must be a positive integer.");
                return;
            }

            // Check if the table number already exists
            if (_tableService.GetTableByNumber(tableNumber) != null)
            {
                _outputHandler.DisplayMessage($"Table number {tableNumber} already exists.");
                return;
            }

            int capacity;
            string capacityStr = _inputHandler.GetValidInput("Capacity (number of seats): ", "Capacity");
            if (!int.TryParse(capacityStr, out capacity) || capacity <= 0)
            {
                _outputHandler.DisplayMessage("Capacity must be a positive integer.");
                return;
            }

            string location = _inputHandler.GetMenuChoice("Location (floor, area...): ");

            // Create a new table
            Table table = new Table(tableNumber, capacity, location);
            _tableService.CreateTable(table);

            _outputHandler.DisplayMessage($"Successfully added table number {tableNumber}");
        }

        private void UpdateTable()
        {
            _outputHandler.DisplayHeader("UPDATE TABLE INFORMATION");

            // Display the list of tables
            var tables = _tableService.GetAllTables();
            if (tables.Count == 0)
            {
                _outputHandler.DisplayMessage("No tables in the system.");
                return;
            }

            DisplayTableList(tables);

            // Select a table to update
            string tableIdStr = _inputHandler.GetValidInput("Enter table ID to update: ", "Table ID");
            var table = _tableService.GetTableById(tableIdStr);

            if (table == null)
            {
                _outputHandler.DisplayMessage("Table not found.");
                return;
            }

            _outputHandler.DisplayHeader($"UPDATE INFORMATION: Table {table.Number}");

            // Update information
            System.Console.WriteLine($"Current table number: {table.Number}");
            string numberStr = _inputHandler.GetMenuChoice("New table number (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(numberStr) && int.TryParse(numberStr, out int newNumber) && newNumber > 0)
            {
                // Check if the new table number already exists
                var existingTable = _tableService.GetTableByNumber(newNumber);
                if (existingTable != null && existingTable.Id != table.Id)
                {
                    _outputHandler.DisplayMessage($"Table number {newNumber} already exists.");
                }
                else
                {
                    table.Number = newNumber;
                }
            }

            System.Console.WriteLine($"Current capacity: {table.Capacity}");
            string capacityStr = _inputHandler.GetMenuChoice("New capacity (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(capacityStr) && int.TryParse(capacityStr, out int newCapacity) && newCapacity > 0)
            {
                table.Capacity = newCapacity;
            }

            System.Console.WriteLine($"Current location: {table.Location}");
            string location = _inputHandler.GetMenuChoice("New location (leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(location))
            {
                table.Location = location;
            }

            System.Console.WriteLine($"Active status: {(table.IsActive ? "Active" : "Inactive")}");
            string activeStr = _inputHandler.GetMenuChoice("Active status (1: Active, 0: Inactive, leave blank to keep current): ");
            if (!string.IsNullOrWhiteSpace(activeStr))
            {
                table.IsActive = activeStr == "1";
            }

            // Save updated information
            _tableService.UpdateTable(table);
            _outputHandler.DisplayMessage($"Successfully updated table number {table.Number}");
        }

        private void ChangeTableStatus()
        {
            _outputHandler.DisplayHeader("CHANGE TABLE STATUS");

            // Display the list of tables
            var tables = _tableService.GetAllTables();
            if (tables.Count == 0)
            {
                _outputHandler.DisplayMessage("No tables in the system.");
                return;
            }

            DisplayTableList(tables);

            // Select table to change status
            string tableIdStr = _inputHandler.GetValidInput("Enter table ID to change status: ", "Table ID");
            var table = _tableService.GetTableById(tableIdStr);

            if (table == null)
            {
                _outputHandler.DisplayMessage("Table not found.");
                return;
            }

            _outputHandler.DisplayHeader($"CHANGE STATUS: Table {table.Number}");
            System.Console.WriteLine($"Current status: {table.Status}");

            // Available statuses
            System.Console.WriteLine("\nAvailable statuses:");
            System.Console.WriteLine("1. Available");
            System.Console.WriteLine("2. Reserved");
            System.Console.WriteLine("3. Occupied");
            System.Console.WriteLine("4. Dirty");

            string choice = _inputHandler.GetValidInput("Select new status: ", "Status");
            
            TableStatus newStatus;
            switch (choice)
            {
                case "1":
                    newStatus = TableStatus.Available;
                    break;
                case "2":
                    newStatus = TableStatus.Reserved;
                    break;
                case "3":
                    newStatus = TableStatus.Occupied;
                    break;
                case "4":
                    newStatus = TableStatus.Dirty;
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }

            // Update status
            _tableService.ChangeTableStatus(table.Id, newStatus);
            _outputHandler.DisplayMessage($"Changed status of table {table.Number} to {newStatus}");
        }

        private void ViewTablesByStatus()
        {
            _outputHandler.DisplayHeader("VIEW TABLES BY STATUS");

            System.Console.WriteLine("Select table status:");
            System.Console.WriteLine("1. Available");
            System.Console.WriteLine("2. Reserved");
            System.Console.WriteLine("3. Occupied");
            System.Console.WriteLine("4. Dirty");

            string choice = _inputHandler.GetValidInput("Your choice: ", "Choice");
            
            TableStatus status;
            switch (choice)
            {
                case "1":
                    status = TableStatus.Available;
                    break;
                case "2":
                    status = TableStatus.Reserved;
                    break;
                case "3":
                    status = TableStatus.Occupied;
                    break;
                case "4":
                    status = TableStatus.Dirty;
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }

            var tables = _tableService.GetTablesByStatus(status);
            
            _outputHandler.DisplayHeader($"TABLES WITH STATUS {status} (Total: {tables.Count})");
            
            if (tables.Count == 0)
            {
                _outputHandler.DisplayMessage($"No tables with status {status} found.");
                return;
            }
            
            DisplayTableList(tables);
        }

        private void DisplayTableList(List<Table> tables)
        {
            System.Console.WriteLine(new string('-', 80));
            System.Console.WriteLine($"{"ID",-10} | {"Number",-6} | {"Capacity",-10} | {"Status",-12} | {"Location",-20} | {"Active",-8}");
            System.Console.WriteLine(new string('-', 80));
            
            foreach (var table in tables)
            {
                // Show first 8 characters of ID for brevity
                string shortId = table.Id.Length > 8 ? table.Id.Substring(0, 8) : table.Id;
                string activeStatus = table.IsActive ? "Yes" : "No";
                System.Console.WriteLine($"{shortId,-10} | {table.Number,-6} | {table.Capacity,-10} | {table.Status,-12} | {table.Location,-20} | {activeStatus,-8}");
            }
            
            System.Console.WriteLine(new string('-', 80));
        }
    }
}