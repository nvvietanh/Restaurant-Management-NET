using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository for managing bill data.
    /// </summary>
    internal class BillRepository : IBillRepository
    {
        private readonly List<Bill> _bills = new List<Bill>();

        public IEnumerable<Bill> GetAll()
        {
            return new List<Bill>(_bills);
        }

        public Bill GetById(string id)
        {
            return _bills.FirstOrDefault(b => b.Id == id);
        }

        public IEnumerable<Bill> GetByOrderId(string orderId)
        {
            return _bills.Where(b => b.OrderId == orderId).ToList();
        }

        public IEnumerable<Bill> GetByTableId(string tableId)
        {
            return _bills.Where(b => b.TableId == tableId).ToList();
        }

        public IEnumerable<Bill> GetByDate(DateTime date)
        {
            return _bills.Where(b => b.BillTime.Date == date.Date).ToList();
        }

        public IEnumerable<Bill> GetUnpaidBills()
        {
            return _bills.Where(b => !b.IsPaid).ToList();
        }

        public void Add(Bill bill)
        {
            if (bill == null)
                throw new ArgumentNullException(nameof(bill));

            _bills.Add(bill);
        }

        public void Update(Bill bill)
        {
            if (bill == null)
                throw new ArgumentNullException(nameof(bill));

            int index = _bills.FindIndex(b => b.Id == bill.Id);
            if (index >= 0)
                _bills[index] = bill;
        }

        public void Delete(string id)
        {
            var bill = GetById(id);
            if (bill != null)
                _bills.Remove(bill);
        }

        public bool Exists(string id)
        {
            return _bills.Any(b => b.Id == id);
        }
    }
}