using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface for managing bill data.
    /// </summary>
    internal interface IBillRepository
    {
        IEnumerable<Bill> GetAll();
        Bill GetById(string id);
        IEnumerable<Bill> GetByOrderId(string orderId);
        IEnumerable<Bill> GetByTableId(string tableId);
        IEnumerable<Bill> GetByDate(DateTime date);
        IEnumerable<Bill> GetUnpaidBills();
        void Add(Bill bill);
        void Update(Bill bill);
        void Delete(string id);
        bool Exists(string id);
    }
}