using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Service for managing bills.
    /// </summary>
    internal class BillService : IBillService
    {
        private readonly IBillRepository _billRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ITableRepository _tableRepository;

        public BillService(
            IBillRepository billRepository,
            IOrderRepository orderRepository,
            ITableRepository tableRepository)
        {
            _billRepository = billRepository ?? throw new ArgumentNullException(nameof(billRepository));
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
        }

        public List<Bill> GetAllBills()
        {
            return _billRepository.GetAll().ToList();
        }

        public Bill GetBillById(string id)
        {
            return _billRepository.GetById(id);
        }

        public List<Bill> GetBillsByOrderId(string orderId)
        {
            return _billRepository.GetByOrderId(orderId).ToList();
        }

        public List<Bill> GetBillsByTableId(string tableId)
        {
            return _billRepository.GetByTableId(tableId).ToList();
        }

        public List<Bill> GetBillsByDate(DateTime date)
        {
            return _billRepository.GetByDate(date).ToList();
        }

        public List<Bill> GetUnpaidBills()
        {
            return _billRepository.GetUnpaidBills().ToList();
        }

        public Bill CreateBill(string orderId, string cashierId)
        {
            // Get the order
            var order = _orderRepository.GetById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            // Calculate subtotal from order
            decimal subtotal = order.TotalAmount;
            
            // Create the bill
            var bill = new Bill(orderId, order.TableId, cashierId, subtotal);
            _billRepository.Add(bill);
            
            // Update order status
            order.UpdateStatus(OrderStatus.Completed);
            order.CompletedTime = DateTime.Now;
            _orderRepository.Update(order);
            
            return bill;
        }

        public void ApplyDiscount(string billId, decimal discountAmount)
        {
            if (discountAmount < 0)
                throw new ArgumentException("Discount amount cannot be negative", nameof(discountAmount));

            var bill = _billRepository.GetById(billId);
            if (bill == null)
                throw new InvalidOperationException($"Bill with ID {billId} not found");
                
            if (bill.IsPaid)
                throw new InvalidOperationException($"Cannot apply discount to a paid bill");

            bill.ApplyDiscount(discountAmount);
            _billRepository.Update(bill);
        }

        public void ProcessPayment(string billId, PaymentMethod paymentMethod)
        {
            var bill = _billRepository.GetById(billId);
            if (bill == null)
                throw new InvalidOperationException($"Bill with ID {billId} not found");

            if (bill.IsPaid)
                throw new InvalidOperationException($"Bill with ID {billId} is already paid");
                
            // Process payment
            bill.MarkAsPaid(paymentMethod);
            _billRepository.Update(bill);
            
            // Update table status to available if needed
            var table = _tableRepository.GetById(bill.TableId);
            if (table != null && (table.Status == TableStatus.Occupied || table.Status == TableStatus.Dirty))
            {
                table.ChangeStatus(TableStatus.Available);
                _tableRepository.Update(table);
            }
        }

        public string GenerateBillReceipt(string billId)
        {
            var bill = _billRepository.GetById(billId);
            if (bill == null)
                throw new InvalidOperationException($"Bill with ID {billId} not found");
                
            var order = _orderRepository.GetById(bill.OrderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {bill.OrderId} not found");

            var sb = new StringBuilder();
            sb.AppendLine("===================================");
            sb.AppendLine("          RESTAURANT BILL          ");
            sb.AppendLine("===================================");
            sb.AppendLine($"Bill #: {bill.Id.Substring(0, 8)}");
            sb.AppendLine($"Date: {bill.BillTime:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Table #: {order.TableId}");
            sb.AppendLine("-----------------------------------");
            sb.AppendLine("ITEMS:");
            
            foreach (var item in order.Items)
            {
                sb.AppendLine($"{item.Quantity} x {item.MenuItemName,-20} ${item.UnitPrice,8:F2} ${item.TotalPrice,8:F2}");
            }
            
            sb.AppendLine("-----------------------------------");
            sb.AppendLine($"Subtotal:               ${bill.Subtotal,8:F2}");
            sb.AppendLine($"Tax (8%):               ${bill.TaxAmount,8:F2}");
            
            if (bill.DiscountAmount > 0)
            {
                sb.AppendLine($"Discount:               ${bill.DiscountAmount,8:F2}");
            }
            
            sb.AppendLine($"TOTAL:                  ${bill.TotalAmount,8:F2}");
            sb.AppendLine("-----------------------------------");
            
            if (bill.IsPaid)
            {
                sb.AppendLine($"Paid via: {bill.PaymentMethod}");
                sb.AppendLine("THANK YOU FOR YOUR VISIT!");
            }
            else
            {
                sb.AppendLine("STATUS: UNPAID");
            }
            
            sb.AppendLine("===================================");
            
            return sb.ToString();
        }

        public decimal CalculateTotalRevenue(DateTime date)
        {
            var bills = _billRepository.GetByDate(date);
            return bills.Where(b => b.IsPaid).Sum(b => b.TotalAmount);
        }
    }
}