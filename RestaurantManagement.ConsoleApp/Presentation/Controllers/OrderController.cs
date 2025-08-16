using RestaurantManagement.ConsoleApp.Business.Services;
using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller for managing orders
    /// </summary>
    internal class OrderController
    {
        private readonly IOrderService _orderService;
        private readonly IMenuService _menuService;
        private readonly ITableService _tableService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;

        public OrderController(
            IOrderService orderService,
            IMenuService menuService,
            ITableService tableService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler)
        {
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
            _menuService = menuService ?? throw new ArgumentNullException(nameof(menuService));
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
                    DisplayOrderMenu();
                    string choice = _inputHandler.GetMenuChoice("Please select a function: ");

                    switch (choice)
                    {
                        case "1":
                            CreateNewOrder();
                            break;
                        case "2":
                            ViewAllOrders();
                            break;
                        case "3":
                            ViewOrderDetails();
                            break;
                        case "4":
                            UpdateOrderStatus();
                            break;
                        case "5":
                            ManageOrderItems();
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            _outputHandler.DisplayMessage("Invalid selection. Please try again.");
                            break;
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

        private void DisplayOrderMenu()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ORDER MANAGEMENT");
            System.Console.WriteLine("1. Create new order");
            System.Console.WriteLine("2. View all orders");
            System.Console.WriteLine("3. View order details");
            System.Console.WriteLine("4. Update order status");
            System.Console.WriteLine("5. Manage order items");
            System.Console.WriteLine("0. Go back");
            System.Console.WriteLine();
        }

        private void CreateNewOrder()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("CREATE NEW ORDER");

            // Display list of tables
            var tables = _tableService.GetAllTables();
            if (tables.Count == 0)
            {
                _outputHandler.DisplayMessage("No tables found.");
                return;
            }

            DisplayTableList(tables);

            // Select table
            string tableId = _inputHandler.GetValidInput("Enter table ID: ", "Table ID");
            var table = _tableService.GetTableById(tableId);
            
            if (table == null)
            {
                _outputHandler.DisplayMessage("Table not found.");
                return;
            }

            // Enter server ID
            string serverId = _inputHandler.GetValidInput("Enter server ID: ", "Server ID");

            try
            {
                // Create new order
                var order = _orderService.CreateOrder(tableId, serverId);
                _outputHandler.DisplayMessage($"Successfully created new order for table {table.Number}.");
                System.Console.WriteLine($"Order ID: {order.Id}");

                // Ask if the user wants to add items to the order
                string addItems = _inputHandler.GetMenuChoice("Do you want to add items to this order? (y/n): ");
                if (addItems.ToLower() == "y")
                {
                    AddItemsToOrder(order.Id);
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to create order: {ex.Message}");
            }
        }

        private void ViewAllOrders()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ORDER LIST");

            System.Console.WriteLine("1. View all orders");
            System.Console.WriteLine("2. View orders by date");
            System.Console.WriteLine("3. View orders by status");
            System.Console.WriteLine("4. View orders by table");

            string choice = _inputHandler.GetMenuChoice("Enter choice: ");
            
            List<Order> orders;
            
            switch (choice)
            {
                case "1":
                    orders = _orderService.GetAllOrders();
                    break;
                case "2":
                    string dateStr = _inputHandler.GetValidInput("Enter date (dd/MM/yyyy): ", "Date");
                    
                    try
                    {
                        DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);
                        orders = _orderService.GetOrdersByDate(date);
                    }
                    catch
                    {
                        _outputHandler.DisplayMessage("Invalid date format.");
                        return;
                    }
                    break;
                case "3":
                    DisplayOrderStatusOptions();
                    string statusStr = _inputHandler.GetValidInput("Enter status: ", "Status");
                    
                    if (!int.TryParse(statusStr, out int statusValue) || !Enum.IsDefined(typeof(OrderStatus), statusValue))
                    {
                        _outputHandler.DisplayMessage("Invalid status.");
                        return;
                    }
                    
                    OrderStatus status = (OrderStatus)statusValue;
                    orders = _orderService.GetOrdersByStatus(status);
                    break;
                case "4":
                    var tables = _tableService.GetAllTables();
                    DisplayTableList(tables);

                    string tableId = _inputHandler.GetValidInput("Enter table ID: ", "Table ID");
                    orders = _orderService.GetOrdersByTable(tableId);
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }
            
            if (orders.Count == 0)
            {
                _outputHandler.DisplayMessage("No orders found.");
                return;
            }
            
            DisplayOrderList(orders);
        }

        private void ViewOrderDetails()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("VIEW ORDER DETAILS");

            string orderId = _inputHandler.GetValidInput("Enter order ID: ", "Order ID");
            var order = _orderService.GetOrderById(orderId);
            
            if (order == null)
            {
                _outputHandler.DisplayMessage("Order not found.");
                return;
            }
            
            DisplayOrderDetail(order);
        }

        private void UpdateOrderStatus()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("UPDATE ORDER STATUS");
            
            // Display list of orders
            var orders = _orderService.GetAllOrders();
            if (orders.Count == 0)
            {
                _outputHandler.DisplayMessage("No orders found.");
                return;
            }
            
            DisplayOrderList(orders);
            
            // Select order
            string orderId = _inputHandler.GetValidInput("Enter order ID to update: ", "Order ID");
            var order = _orderService.GetOrderById(orderId);
            
            if (order == null)
            {
                _outputHandler.DisplayMessage("Order not found.");
                return;
            }
            
            _outputHandler.DisplayHeader($"UPDATE ORDER STATUS: {order.Id}");
            System.Console.WriteLine($"Current status: {order.Status}");
            
            // Available statuses
            DisplayOrderStatusOptions();
            
            string statusStr = _inputHandler.GetValidInput("Select new status: ", "Status");
            
            if (!int.TryParse(statusStr, out int statusValue) || !Enum.IsDefined(typeof(OrderStatus), statusValue))
            {
                _outputHandler.DisplayMessage("Invalid status.");
                return;
            }
            
            OrderStatus newStatus = (OrderStatus)statusValue;
            
            try
            {
                _orderService.UpdateOrderStatus(order.Id, newStatus);
                _outputHandler.DisplayMessage($"Order status updated to {newStatus}");
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to update status: {ex.Message}");
            }
        }

        private void ManageOrderItems()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("MANAGE ORDER ITEMS");
            
            // Display list of orders
            var orders = _orderService.GetAllOrders();
            if (orders.Count == 0)
            {
                _outputHandler.DisplayMessage("No orders found.");
                return;
            }
            
            DisplayOrderList(orders);
            
            // Select order
            string orderId = _inputHandler.GetValidInput("Enter order ID: ", "Order ID");
            var order = _orderService.GetOrderById(orderId);
            
            if (order == null)
            {
                _outputHandler.DisplayMessage("Order not found.");
                return;
            }
            
            bool exit = false;
            
            while (!exit)
            {
                _outputHandler.ClearAndReset();
                _outputHandler.DisplayHeader($"MANAGE ITEMS - ORDER: {order.Id}");
                
                // Display order information
                DisplayOrderDetail(order);
                
                System.Console.WriteLine("\nSelect an action:");
                System.Console.WriteLine("1. Add item");
                System.Console.WriteLine("2. Remove item");
                System.Console.WriteLine("3. Update item status");
                System.Console.WriteLine("0. Go back");
                
                string choice = _inputHandler.GetMenuChoice("Your choice: ");
                
                switch (choice)
                {
                    case "1":
                        AddItemsToOrder(order.Id);
                        break;
                    case "2":
                        RemoveItemFromOrder(order.Id);
                        break;
                    case "3":
                        UpdateOrderItemStatus(order.Id);
                        break;
                    case "0":
                        exit = true;
                        break;
                    default:
                        _outputHandler.DisplayMessage("Invalid choice.");
                        break;
                }
                
                if (!exit)
                {
                    // Refresh order data
                    order = _orderService.GetOrderById(order.Id);
                    _inputHandler.WaitForKeyPress();
                }
            }
        }

        private void AddItemsToOrder(string orderId)
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("ADD ITEMS TO ORDER");
            
            // Display menu categories
            var categories = _menuService.GetActiveCategories();
            if (categories.Count == 0)
            {
                _outputHandler.DisplayMessage("No categories found.");
                return;
            }
            
            System.Console.WriteLine("Menu categories:");
            System.Console.WriteLine(new string('-', 70));
            System.Console.WriteLine($"{"No.",-5} | {"ID",-10} | {"Category name",-30} | {"Description",-20}");
            System.Console.WriteLine(new string('-', 70));
            
            for (int i = 0; i < categories.Count; i++)
            {
                var category = categories[i];
                string shortId = category.Id.Length > 8 ? category.Id.Substring(0, 8) : category.Id;
                string description = category.Description?.Length > 20 ? category.Description.Substring(0, 17) + "..." : category.Description ?? "";
                
                System.Console.WriteLine($"{i + 1,-5} | {shortId,-10} | {category.Name,-30} | {description,-20}");
            }
            
            System.Console.WriteLine(new string('-', 70));
            
            // Select category
            string categorySelectionStr = _inputHandler.GetValidInput("Select category (enter No.): ", "No.");
            if (!int.TryParse(categorySelectionStr, out int categoryIndex) || categoryIndex < 1 || categoryIndex > categories.Count)
            {
                _outputHandler.DisplayMessage("Invalid selection.");
                return;
            }
            
            var selectedCategory = categories[categoryIndex - 1];
            
            // Display menu items in the selected category
            var menuItems = _menuService.GetMenuItemsByCategory(selectedCategory.Id).Where(i => i.IsActive).ToList();
            if (menuItems.Count == 0)
            {
                _outputHandler.DisplayMessage($"No menu items in category '{selectedCategory.Name}'.");
                return;
            }
            
            System.Console.WriteLine($"\nMenu items in '{selectedCategory.Name}':");
            System.Console.WriteLine(new string('-', 80));
            System.Console.WriteLine($"{"No.",-5} | {"ID",-10} | {"Item name",-30} | {"Price",-10} | {"Description",-20}");
            System.Console.WriteLine(new string('-', 80));
            
            for (int i = 0; i < menuItems.Count; i++)
            {
                var item = menuItems[i];
                string shortId = item.Id.Length > 8 ? item.Id.Substring(0, 8) : item.Id;
                string description = item.Description?.Length > 20 ? item.Description.Substring(0, 17) + "..." : item.Description ?? "";
                
                System.Console.WriteLine($"{i + 1,-5} | {shortId,-10} | {item.Name,-30} | {item.Price,-10:C0} | {description,-20}");
            }
            
            System.Console.WriteLine(new string('-', 80));
            
            // Select menu item
            string menuItemSelectionStr = _inputHandler.GetValidInput("Select menu item (enter No.): ", "No.");
            if (!int.TryParse(menuItemSelectionStr, out int menuItemIndex) || menuItemIndex < 1 || menuItemIndex > menuItems.Count)
            {
                _outputHandler.DisplayMessage("Invalid selection.");
                return;
            }
            
            var selectedMenuItem = menuItems[menuItemIndex - 1];
            
            // If the menu item has options, display and allow choosing one
            MenuItemOption selectedOption = null;
            decimal finalPrice = selectedMenuItem.Price;
            
            if (selectedMenuItem.Options.Count > 0)
            {
                System.Console.WriteLine($"\nOptions for '{selectedMenuItem.Name}':");
                System.Console.WriteLine(new string('-', 60));
                System.Console.WriteLine($"{"No.",-5} | {"Option name",-30} | {"Extra price",-10} | {"Default",-8}");
                System.Console.WriteLine(new string('-', 60));
                
                for (int i = 0; i < selectedMenuItem.Options.Count; i++)
                {
                    var option = selectedMenuItem.Options[i];
                    System.Console.WriteLine($"{i + 1,-5} | {option.Name,-30} | {option.AdditionalPrice,-10:C0} | {(option.IsDefault ? "Yes" : "No"),-8}");
                }
                
                System.Console.WriteLine(new string('-', 60));
                
                string optionSelectionStr = _inputHandler.GetMenuChoice("Select option (enter No., leave empty for none): ");
                if (!string.IsNullOrWhiteSpace(optionSelectionStr) && int.TryParse(optionSelectionStr, out int optionIndex) && optionIndex >= 1 && optionIndex <= selectedMenuItem.Options.Count)
                {
                    selectedOption = selectedMenuItem.Options[optionIndex - 1];
                    finalPrice += selectedOption.AdditionalPrice;
                }
                else
                {
                    // Use default option if available
                    selectedOption = selectedMenuItem.Options.FirstOrDefault(o => o.IsDefault);
                    if (selectedOption != null)
                    {
                        finalPrice += selectedOption.AdditionalPrice;
                    }
                }
            }
            
            // Enter quantity
            string quantityStr = _inputHandler.GetValidInput("Quantity: ", "Quantity");
            if (!int.TryParse(quantityStr, out int quantity) || quantity <= 0)
            {
                _outputHandler.DisplayMessage("Invalid quantity.");
                return;
            }
            
            // Special instructions
            string specialInstructions = _inputHandler.GetMenuChoice("Special instructions (optional): ");
            
            try
            {
                // Add menu item to the order
                string menuItemName = selectedMenuItem.Name;
                if (selectedOption != null)
                {
                    menuItemName += $" - {selectedOption.Name}";
                }
                
                var orderItem = _orderService.AddOrderItem(orderId, selectedMenuItem.Id, menuItemName, quantity, finalPrice);
                
                if (!string.IsNullOrWhiteSpace(specialInstructions))
                {
                    orderItem.SpecialInstructions = specialInstructions;
                    _orderService.UpdateOrderItem(orderId, orderItem);
                }
                
                _outputHandler.DisplayMessage($"Added {quantity} {menuItemName} to the order.");
                
                // Ask to continue adding items
                string continueStr = _inputHandler.GetMenuChoice("Do you want to add another item? (y/n): ");
                if (continueStr.ToLower() == "y")
                {
                    AddItemsToOrder(orderId);
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to add item: {ex.Message}");
            }
        }

        private void RemoveItemFromOrder(string orderId)
        {
            var order = _orderService.GetOrderById(orderId);
            if (order == null)
            {
                _outputHandler.DisplayMessage("Order not found.");
                return;
            }
            
            if (order.Items.Count == 0)
            {
                _outputHandler.DisplayMessage("The order has no items.");
                return;
            }
            
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("REMOVE ITEM FROM ORDER");
            
            // Display items in the order
            DisplayOrderItemList(order.Items);
            
            // Select item to remove
            string itemId = _inputHandler.GetValidInput("Enter item ID to remove: ", "Item ID");
            var item = order.Items.FirstOrDefault(i => i.Id == itemId);
            
            if (item == null)
            {
                _outputHandler.DisplayMessage("Item not found in this order.");
                return;
            }
            
            string confirmStr = _inputHandler.GetMenuChoice($"Are you sure you want to remove {item.Quantity} {item.MenuItemName}? (y/n): ");
            if (confirmStr.ToLower() != "y")
            {
                _outputHandler.DisplayMessage("Delete operation cancelled.");
                return;
            }
            
            try
            {
                _orderService.RemoveOrderItem(orderId, itemId);
                _outputHandler.DisplayMessage($"Removed {item.MenuItemName} from the order.");
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to remove item: {ex.Message}");
            }
        }

        private void UpdateOrderItemStatus(string orderId)
        {
            var order = _orderService.GetOrderById(orderId);
            if (order == null)
            {
                _outputHandler.DisplayMessage("Order not found.");
                return;
            }
            
            if (order.Items.Count == 0)
            {
                _outputHandler.DisplayMessage("The order has no items.");
                return;
            }
            
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("UPDATE ITEM STATUS");
            
            // Display items in the order
            DisplayOrderItemList(order.Items);
            
            // Select item to update
            string itemId = _inputHandler.GetValidInput("Enter item ID to update: ", "Item ID");
            var item = order.Items.FirstOrDefault(i => i.Id == itemId);
            
            if (item == null)
            {
                _outputHandler.DisplayMessage("Item not found in this order.");
                return;
            }
            
            _outputHandler.DisplayHeader($"UPDATE STATUS: {item.MenuItemName}");
            System.Console.WriteLine($"Current status: {item.Status}");
            
            // Available statuses
            DisplayOrderStatusOptions();
            
            string statusStr = _inputHandler.GetValidInput("Select new status: ", "Status");
            
            if (!int.TryParse(statusStr, out int statusValue) || !Enum.IsDefined(typeof(OrderStatus), statusValue))
            {
                _outputHandler.DisplayMessage("Invalid status.");
                return;
            }
            
            OrderStatus newStatus = (OrderStatus)statusValue;
            
            try
            {
                _orderService.UpdateOrderItemStatus(orderId, itemId, newStatus);
                _outputHandler.DisplayMessage($"Updated item status to {newStatus}");
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to update status: {ex.Message}");
            }
        }

        private void DisplayOrderList(List<Order> orders)
        {
            System.Console.WriteLine(new string('-', 95));
            System.Console.WriteLine($"{"ID",-10} | {"Table",-5} | {"Time",-16} | {"Status",-12} | {"Items",-7} | {"Total",-12} | {"Completed",-16}");
            System.Console.WriteLine(new string('-', 95));
            
            foreach (var order in orders.OrderByDescending(o => o.OrderTime))
            {
                string shortId = order.Id.Length > 8 ? order.Id.Substring(0, 8) : order.Id;
                int tableNumber = _tableService.GetTableById(order.TableId)?.Number ?? 0;
                string completedTime = order.CompletedTime.HasValue ? order.CompletedTime.Value.ToString("dd/MM/yyyy HH:mm") : "-";
                
                System.Console.WriteLine($"{shortId,-10} | {tableNumber,-5} | {order.OrderTime.ToString("dd/MM/yyyy HH:mm"),-16} | {order.Status,-12} | {order.Items.Count,-7} | {order.TotalAmount,-12:C0} | {completedTime,-16}");
            }
            
            System.Console.WriteLine(new string('-', 95));
        }

        private void DisplayOrderDetail(Order order)
        {
            int tableNumber = _tableService.GetTableById(order.TableId)?.Number ?? 0;
            
            System.Console.WriteLine($"Order ID: {order.Id}");
            System.Console.WriteLine($"Table: {tableNumber}");
            System.Console.WriteLine($"Server: {order.ServerId}");
            System.Console.WriteLine($"Order time: {order.OrderTime.ToString("dd/MM/yyyy HH:mm")}");
            System.Console.WriteLine($"Status: {order.Status}");
            
            if (order.CompletedTime.HasValue)
            {
                System.Console.WriteLine($"Completed time: {order.CompletedTime.Value.ToString("dd/MM/yyyy HH:mm")}");
            }
            
            if (!string.IsNullOrWhiteSpace(order.Notes))
            {
                System.Console.WriteLine($"Notes: {order.Notes}");
            }
            
            System.Console.WriteLine($"Total amount: {order.TotalAmount:C0}");
            
            // Display order items
            if (order.Items.Count > 0)
            {
                System.Console.WriteLine("\nOrder items:");
                DisplayOrderItemList(order.Items);
            }
            else
            {
                System.Console.WriteLine("\nThis order has no items yet.");
            }
        }

        private void DisplayOrderItemList(List<OrderItem> items)
        {
            System.Console.WriteLine(new string('-', 100));
            System.Console.WriteLine($"{"ID",-10} | {"Item name",-30} | {"Quantity",-10} | {"Unit price",-10} | {"Amount",-12} | {"Status",-12}");
            System.Console.WriteLine(new string('-', 100));
            
            foreach (var item in items)
            {
                string shortId = item.Id.Length > 8 ? item.Id.Substring(0, 8) : item.Id;
                System.Console.WriteLine($"{shortId,-10} | {item.MenuItemName,-30} | {item.Quantity,-10} | {item.UnitPrice,-10:C0} | {item.TotalPrice,-12:C0} | {item.Status,-12}");
                
                if (!string.IsNullOrWhiteSpace(item.SpecialInstructions))
                {
                    System.Console.WriteLine($"    Note: {item.SpecialInstructions}");
                }
            }
            
            System.Console.WriteLine(new string('-', 100));
        }

        private void DisplayOrderStatusOptions()
        {
            System.Console.WriteLine("Available statuses:");
            System.Console.WriteLine($"{(int)OrderStatus.Pending} - {OrderStatus.Pending}");
            System.Console.WriteLine($"{(int)OrderStatus.InKitchen} - {OrderStatus.InKitchen}");
            System.Console.WriteLine($"{(int)OrderStatus.Preparing} - {OrderStatus.Preparing}");
            System.Console.WriteLine($"{(int)OrderStatus.Ready} - {OrderStatus.Ready}");
            System.Console.WriteLine($"{(int)OrderStatus.Served} - {OrderStatus.Served}");
            System.Console.WriteLine($"{(int)OrderStatus.Completed} - {OrderStatus.Completed}");
            System.Console.WriteLine($"{(int)OrderStatus.Cancelled} - {OrderStatus.Cancelled}");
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
