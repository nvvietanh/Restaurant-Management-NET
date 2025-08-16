using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents a bill in a restaurant management system.
    /// </summary>
    public class Bill
    {
        public string Id { get; set; }
        public string OrderId { get; set; }
        public string TableId { get; set; }
        public string CashierId { get; set; }
        public DateTime BillTime { get; set; }
        public decimal Subtotal { get; set; }  // Amount before tax and discount
        public decimal TaxAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal TotalAmount { get; set; }  // Final amount after tax and discount
        public PaymentMethod PaymentMethod { get; set; }
        public bool IsPaid { get; set; }
        public string Notes { get; set; } = string.Empty;

        public Bill()
        {
            Id = Guid.NewGuid().ToString();
            BillTime = DateTime.Now;
            IsPaid = false;
        }

        public Bill(string orderId, string tableId, string cashierId, decimal subtotal)
        {
            Id = Guid.NewGuid().ToString();
            OrderId = orderId;
            TableId = tableId;
            CashierId = cashierId;
            BillTime = DateTime.Now;
            Subtotal = subtotal;
            IsPaid = false;

            // By default, set VAT at 10%
            TaxAmount = Math.Round(subtotal * 0.1m, 2);
            TotalAmount = Subtotal + TaxAmount;
        }

        public void ApplyDiscount(decimal discount)
        {
            DiscountAmount = discount;
            CalculateTotal();
        }

        private void CalculateTotal()
        {
            TotalAmount = Subtotal + TaxAmount - DiscountAmount;
        }

        public void MarkAsPaid(PaymentMethod method)
        {
            PaymentMethod = method;
            IsPaid = true;
        }
    }

    /// <summary>
    /// Payment method
    /// </summary>
    public enum PaymentMethod
    {
        Cash,
        Card,
        MobileWallet,
        BankTransfer
    }
}