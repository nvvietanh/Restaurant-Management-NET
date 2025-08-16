using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Presentation.Controllers
{
    /// <summary>
    /// Controller for managing bills.
    /// </summary>
    internal class BillController
    {
        private readonly IBillService _billService;
        private readonly IOrderService _orderService;
        private readonly IConsoleInputHandler _inputHandler;
        private readonly IConsoleOutputHandler _outputHandler;

        private enum BillMenuOption
        {
            Back = 0,
            CreateNewBill = 1,
            ViewAllBills = 2,
            ViewBillDetails = 3,
            ProcessPayment = 4,
            ApplyDiscount = 5,
            ViewRevenueReport = 6
        }

        public BillController(
            IBillService billService,
            IOrderService orderService,
            IConsoleInputHandler inputHandler,
            IConsoleOutputHandler outputHandler)
        {
            _billService = billService ?? throw new ArgumentNullException(nameof(billService));
            _orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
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
                    DisplayBillMenu();
                    string choiceInput = _inputHandler.GetMenuChoice("Enter choice: ");

                    if (Enum.TryParse(choiceInput, out BillMenuOption choice))
                    {
                        switch (choice)
                        {
                            case BillMenuOption.CreateNewBill:
                                CreateBill();
                                break;
                            case BillMenuOption.ViewAllBills:
                                ViewAllBills();
                                break;
                            case BillMenuOption.ViewBillDetails:
                                ViewBillDetails();
                                break;
                            case BillMenuOption.ProcessPayment:
                                ProcessPayment();
                                break;
                            case BillMenuOption.ApplyDiscount:
                                ApplyDiscount();
                                break;
                            case BillMenuOption.ViewRevenueReport:
                                ViewRevenueReport();
                                break;
                            case BillMenuOption.Back:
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

        private void DisplayBillMenu()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("BILL MANAGEMENT");
            System.Console.WriteLine("1. Create New Bill");
            System.Console.WriteLine("2. View All Bills");
            System.Console.WriteLine("3. View Bill Details");
            System.Console.WriteLine("4. Process Payment");
            System.Console.WriteLine("5. Apply Discount");
            System.Console.WriteLine("6. View Revenue Report");
            System.Console.WriteLine("0. Back");
            System.Console.WriteLine();
        }

        private void CreateBill()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("CREATE NEW BILL");

            // Display the list of orders that have not been served or completed
            var orders = _orderService.GetAllOrders()
                .Where(o => o.Status == OrderStatus.Served || o.Status == OrderStatus.Completed)
                .ToList();

            if (orders.Count == 0)
            {
                _outputHandler.DisplayMessage("No orders found.");
                return;
            }

            DisplayOrderList(orders);

            // Select order to create bill
            string orderId = _inputHandler.GetValidInput("Enter the order ID to create a bill: ", "Order ID");
            var order = orders.FirstOrDefault(o => o.Id == orderId);

            if (order == null)
            {
                _outputHandler.DisplayMessage("Order does not exist or is not in a valid status.");
                return;
            }

            // Check if the order already has a bill
            var existingBills = _billService.GetBillsByOrderId(orderId);
            if (existingBills.Any())
            {
                _outputHandler.DisplayMessage("This order already has a bill. Cannot create a new bill.");
                System.Console.WriteLine("Existing bills:");
                DisplayBillList(existingBills);
                return;
            }

            // Enter cashier ID
            string cashierId = _inputHandler.GetValidInput("Enter cashier ID: ", "Cashier ID");

            try
            {
                // Create new bill
                var bill = _billService.CreateBill(orderId, cashierId);
                _outputHandler.DisplayMessage($"Successfully created new bill. ID: {bill.Id}");

                // Display bill details
                DisplayBillDetail(bill);

                // Print bill
                string printBillStr = _inputHandler.GetMenuChoice("Do you want to print the bill? (y/n): ");
                if (printBillStr.ToLower() == "y")
                {
                    var receipt = _billService.GenerateBillReceipt(bill.Id);
                    System.Console.WriteLine("\n" + receipt);
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to create bill: {ex.Message}");
            }
        }
        private void ViewAllBills()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("BILL LIST");

            System.Console.WriteLine("1. View all bills");
            System.Console.WriteLine("2. View bills by date");
            System.Console.WriteLine("3. View unpaid bills");

            string choice = _inputHandler.GetMenuChoice("Your choice: ");

            List<Bill> bills;

            switch (choice)
            {
                case "1":
                    bills = _billService.GetAllBills();
                    break;
                case "2":
                    string dateStr = _inputHandler.GetValidInput("Enter date (dd/MM/yyyy): ", "Date");

                    try
                    {
                        DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);
                        bills = _billService.GetBillsByDate(date);
                    }
                    catch
                    {
                        _outputHandler.DisplayMessage("Invalid date format.");
                        return;
                    }
                    break;
                case "3":
                    bills = _billService.GetUnpaidBills();
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }

            if (bills.Count == 0)
            {
                _outputHandler.DisplayMessage("No bills found.");
                return;
            }

            DisplayBillList(bills);
        }

        private void ViewBillDetails()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("VIEW BILL DETAILS");

            string billId = _inputHandler.GetValidInput("Enter bill ID: ", "Bill ID");
            var bill = _billService.GetBillById(billId);

            if (bill == null)
            {
                _outputHandler.DisplayMessage("Bill does not exist.");
                return;
            }

            DisplayBillDetail(bill);

            // Ask if want to print the bill
            string printBillStr = _inputHandler.GetMenuChoice("Do you want to print the bill? (y/n): ");
            if (printBillStr.ToLower() == "y")
            {
                var receipt = _billService.GenerateBillReceipt(bill.Id);
                System.Console.WriteLine("\n" + receipt);
            }
        }

        private void ProcessPayment()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("PROCESS PAYMENT");

            // Display list of unpaid bills
            var unpaidBills = _billService.GetUnpaidBills();
            if (unpaidBills.Count == 0)
            {
                _outputHandler.DisplayMessage("No unpaid bills found.");
                return;
            }

            DisplayBillList(unpaidBills);

            // Select bill to process payment
            string billId = _inputHandler.GetValidInput("Enter the bill ID to process payment: ", "Bill ID");

            ProcessPaymentForBill(billId);
        }

        private void ProcessPaymentForBill(string billId)
        {
            var bill = _billService.GetBillById(billId);
            if (bill == null)
            {
                _outputHandler.DisplayMessage("Bill does not exist.");
                return;
            }

            if (bill.IsPaid)
            {
                _outputHandler.DisplayMessage("This bill has already been paid.");
                return;
            }

            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader($"PAY BILL: {bill.Id}");
            DisplayBillDetail(bill);

            // Select payment method
            System.Console.WriteLine("\nSelect payment method:");
            System.Console.WriteLine("1. Cash");
            System.Console.WriteLine("2. Credit/Debit Card");
            System.Console.WriteLine("3. Mobile Wallet");
            System.Console.WriteLine("4. Bank Transfer");

            string paymentMethodStr = _inputHandler.GetValidInput("Payment method: ", "Payment method");

            PaymentMethod paymentMethod;
            switch (paymentMethodStr)
            {
                case "1":
                    paymentMethod = PaymentMethod.Cash;
                    break;
                case "2":
                    paymentMethod = PaymentMethod.Card;
                    break;
                case "3":
                    paymentMethod = PaymentMethod.MobileWallet;
                    break;
                case "4":
                    paymentMethod = PaymentMethod.BankTransfer;
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid payment method.");
                    return;
            }

            try
            {
                _billService.ProcessPayment(bill.Id, paymentMethod);
                _outputHandler.DisplayMessage($"Successfully paid the bill using {paymentMethod}.");

                // Print bill
                string printBillStr = _inputHandler.GetMenuChoice("Do you want to print the bill? (y/n): ");
                if (printBillStr.ToLower() == "y")
                {
                    var receipt = _billService.GenerateBillReceipt(bill.Id);
                    System.Console.WriteLine("\n" + receipt);
                }
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to process payment: {ex.Message}");
            }
        }

        private void ApplyDiscount()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("APPLY DISCOUNT");

            // Display list of unpaid bills
            var unpaidBills = _billService.GetUnpaidBills();
            if (unpaidBills.Count == 0)
            {
                _outputHandler.DisplayMessage("No unpaid bills found.");
                return;
            }

            DisplayBillList(unpaidBills);

            // Select bill to apply discount
            string billId = _inputHandler.GetValidInput("Enter the bill ID to apply discount: ", "Bill ID");

            ApplyDiscountToBill(billId);
        }

        private void ApplyDiscountToBill(string billId)
        {
            var bill = _billService.GetBillById(billId);
            if (bill == null)
            {
                _outputHandler.DisplayMessage("Bill does not exist.");
                return;
            }

            if (bill.IsPaid)
            {
                _outputHandler.DisplayMessage("This bill has already been paid. Cannot apply discount.");
                return;
            }

            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader($"APPLY DISCOUNT TO BILL: {bill.Id}");
            DisplayBillDetail(bill);

            System.Console.WriteLine("\nSelect discount type:");
            System.Console.WriteLine("1. Discount by amount");
            System.Console.WriteLine("2. Discount by percentage");

            string discountTypeStr = _inputHandler.GetMenuChoice("Discount type: ");

            decimal discountAmount = 0;

            switch (discountTypeStr)
            {
                case "1":
                    string amountStr = _inputHandler.GetValidInput("Discount amount: ", "Discount amount");
                    if (!decimal.TryParse(amountStr, out discountAmount) || discountAmount <= 0)
                    {
                        _outputHandler.DisplayMessage("Invalid discount amount.");
                        return;
                    }

                    if (discountAmount > bill.Subtotal)
                    {
                        _outputHandler.DisplayMessage($"Discount amount cannot be greater than subtotal ({bill.Subtotal:C0}).");
                        return;
                    }
                    break;

                case "2":
                    string percentStr = _inputHandler.GetValidInput("Discount percentage (%): ", "Discount percentage");
                    if (!decimal.TryParse(percentStr, out decimal discountPercent) || discountPercent <= 0 || discountPercent > 100)
                    {
                        _outputHandler.DisplayMessage("Invalid discount percentage. Must be between 1% and 100%.");
                        return;
                    }

                    discountAmount = Math.Round(bill.Subtotal * discountPercent / 100, 0);
                    break;

                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    return;
            }

            try
            {
                _billService.ApplyDiscount(bill.Id, discountAmount);
                _outputHandler.DisplayMessage($"Successfully applied discount of {discountAmount:C0} to the bill.");

                // Display bill after discount
                bill = _billService.GetBillById(bill.Id);
                DisplayBillDetail(bill);
            }
            catch (Exception ex)
            {
                _outputHandler.DisplayError($"Unable to apply discount: {ex.Message}");
            }
        }

        private void ViewRevenueReport()
        {
            _outputHandler.ClearAndReset();
            _outputHandler.DisplayHeader("REVENUE REPORT");

            System.Console.WriteLine("1. Revenue by day");
            System.Console.WriteLine("2. Revenue by month");

            string choice = _inputHandler.GetMenuChoice("Please choose an option: ");

            switch (choice)
            {
                case "1":
                    ViewDailyRevenue();
                    break;
                case "2":
                    ViewMonthlyRevenue();
                    break;
                default:
                    _outputHandler.DisplayMessage("Invalid choice.");
                    break;
            }
        }

        private void ViewDailyRevenue()
        {
            string dateStr = _inputHandler.GetValidInput("Please enter the date (dd/MM/yyyy): ", "Date");

            try
            {
                _outputHandler.ClearAndReset();
                DateTime date = DateTime.ParseExact(dateStr, "dd/MM/yyyy", null);
                decimal revenue = _billService.CalculateTotalRevenue(date);

                _outputHandler.DisplayHeader($"REVENUE REPORT FOR {date.ToString("dd/MM/yyyy")}");
                System.Console.WriteLine($"Total Revenue: {revenue:C0}");

                // Display list of bills for the day
                var bills = _billService.GetBillsByDate(date);
                if (bills.Count > 0)
                {
                    System.Console.WriteLine($"\nNumber of bills: {bills.Count}");
                    System.Console.WriteLine($"Number of paid bills: {bills.Count(b => b.IsPaid)}");
                    System.Console.WriteLine($"Number of unpaid bills: {bills.Count(b => !b.IsPaid)}");

                    DisplayBillList(bills);
                }
                else
                {
                    System.Console.WriteLine("No bills found for this date.");
                }
            }
            catch
            {
                _outputHandler.DisplayMessage("Invalid date format.");
            }
        }

        private void ViewMonthlyRevenue()
        {
            string monthStr = _inputHandler.GetValidInput("Please enter the month (MM/yyyy): ", "Month");

            try
            {
                _outputHandler.ClearAndReset();
                DateTime month = DateTime.ParseExact(monthStr, "MM/yyyy", null);

                // Calculate total revenue for the month
                decimal totalRevenue = 0;
                int daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);

                System.Console.WriteLine($"REVENUE REPORT FOR {month.ToString("MM/yyyy")}");
                System.Console.WriteLine(new string('-', 40));
                System.Console.WriteLine($"{"Date",-10} | {"Revenue",-15} | {"Number of Bills",-7}");
                System.Console.WriteLine(new string('-', 40));

                for (int day = 1; day <= daysInMonth; day++)
                {
                    DateTime date = new DateTime(month.Year, month.Month, day);

                    if (date > DateTime.Now)
                        break;

                    decimal dailyRevenue = _billService.CalculateTotalRevenue(date);
                    totalRevenue += dailyRevenue;

                    var bills = _billService.GetBillsByDate(date);
                    if (bills.Count > 0 || dailyRevenue > 0)
                    {
                        System.Console.WriteLine($"{day,-10} | {dailyRevenue,-15:C0} | {bills.Count,-7}");
                    }
                }

                System.Console.WriteLine(new string('-', 40));
                System.Console.WriteLine($"TOTAL REVENUE: {totalRevenue:C0}");
            }
            catch
            {
                _outputHandler.DisplayMessage("Invalid month format.");
            }
        }

        private void DisplayBillList(List<Bill> bills)
        {
            System.Console.WriteLine(new string('-', 100));
            System.Console.WriteLine($"{"ID",-10} | {"Order ID",-10} | {"Time",-16} | {"Subtotal",-12} | {"Discount",-10} | {"Total",-12} | {"Paid",-12}");
            System.Console.WriteLine(new string('-', 100));

            foreach (var bill in bills.OrderByDescending(b => b.BillTime))
            {
                string shortId = bill.Id.Length > 8 ? bill.Id.Substring(0, 8) : bill.Id;
                string orderShortId = bill.OrderId.Length > 8 ? bill.OrderId.Substring(0, 8) : bill.OrderId;
                string paidStatus = bill.IsPaid ? "Paid" : "Unpaid";

                System.Console.WriteLine($"{shortId,-10} | {orderShortId,-10} | {bill.BillTime.ToString("dd/MM/yyyy HH:mm"),-16} | {bill.Subtotal,-12:C0} | {bill.DiscountAmount,-10:C0} | {bill.TotalAmount,-12:C0} | {paidStatus,-12}");
            }

            System.Console.WriteLine(new string('-', 100));
        }

        private void DisplayBillDetail(Bill bill)
        {
            var order = _orderService.GetOrderById(bill.OrderId);

            System.Console.WriteLine($"Bill ID: {bill.Id}");
            System.Console.WriteLine($"Order ID: {bill.OrderId}");
            System.Console.WriteLine($"Table: {bill.TableId}");
            System.Console.WriteLine($"Cashier: {bill.CashierId}");
            System.Console.WriteLine($"Time: {bill.BillTime.ToString("dd/MM/yyyy HH:mm")}");
            System.Console.WriteLine($"Subtotal before tax and discount: {bill.Subtotal:C0}");

            if (bill.DiscountAmount > 0)
            {
                System.Console.WriteLine($"Discount: {bill.DiscountAmount:C0}");
            }

            System.Console.WriteLine($"Total payment amount: {bill.TotalAmount:C0}");
            System.Console.WriteLine($"Payment status: {(bill.IsPaid ? "Paid" : "Unpaid")}");

            if (bill.IsPaid)
            {
                System.Console.WriteLine($"Payment method: {bill.PaymentMethod}");
            }

            if (!string.IsNullOrWhiteSpace(bill.Notes))
            {
                System.Console.WriteLine($"Notes: {bill.Notes}");
            }

            // Display the list of menu items in the order
            if (order != null && order.Items.Count > 0)
            {
                System.Console.WriteLine("\nItems in the order:");
                System.Console.WriteLine(new string('-', 80));
                System.Console.WriteLine($"{"STT",-5} | {"Name",-30} | {"Quantity",-10} | {"Unit Price",-10} | {"Total Price",-12}");
                System.Console.WriteLine(new string('-', 80));

                for (int i = 0; i < order.Items.Count; i++)
                {
                    var item = order.Items[i];
                    System.Console.WriteLine($"{i + 1,-5} | {item.MenuItemName,-30} | {item.Quantity,-10} | {item.UnitPrice,-10:C0} | {item.TotalPrice,-12:C0}");
                }

                System.Console.WriteLine(new string('-', 80));
            }
        }

        private void DisplayOrderList(List<Order> orders)
        {
            System.Console.WriteLine(new string('-', 80));
            System.Console.WriteLine($"{"ID",-10} | {"Table",-5} | {"Time",-16} | {"Status",-12} | {"Items",-7} | {"Total",-12}");
            System.Console.WriteLine(new string('-', 80));

            foreach (var order in orders)
            {
                string shortId = order.Id.Length > 8 ? order.Id.Substring(0, 8) : order.Id;
                System.Console.WriteLine($"{shortId,-10} | {order.TableId,-5} | {order.OrderTime.ToString("dd/MM/yyyy HH:mm"),-16} | {order.Status,-12} | {order.Items.Count,-7} | {order.TotalAmount,-12:C0}");
            }

            System.Console.WriteLine(new string('-', 80));
        }
    }
}