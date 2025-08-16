using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Defines operations for managing and retrieving bill data.
    /// </summary>
    internal interface IBillService
    {
        List<Bill> GetAllBills();
        Bill GetBillById(string id);
        List<Bill> GetBillsByOrderId(string orderId);
        List<Bill> GetBillsByTableId(string tableId);
        List<Bill> GetBillsByDate(DateTime date);
        List<Bill> GetUnpaidBills();
        Bill CreateBill(string orderId, string cashierId);
        void ApplyDiscount(string billId, decimal discountAmount);
        void ProcessPayment(string billId, PaymentMethod paymentMethod);
        string GenerateBillReceipt(string billId);
        decimal CalculateTotalRevenue(DateTime date);
    }
}