using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class BillRepositoryEf : EfRepository<Bill>, IBillRepository
    {
        public BillRepositoryEf(RestaurantDbContext db) : base(db) { }

        public IEnumerable<Bill> GetByOrderId(string orderId)
        {
            return _set.Where(b => b.OrderId == orderId).ToList();
        }

        public IEnumerable<Bill> GetByTableId(string tableId)
        {
            return _set.Where(b => b.TableId == tableId).ToList();
        }

        public IEnumerable<Bill> GetByDate(DateTime date)
        {
            var d = date.Date;
            return _set.Where(b => b.BillTime.Date == d).ToList();
        }

        public IEnumerable<Bill> GetUnpaidBills()
        {
            return _set.Where(b => !b.IsPaid).ToList();
        }

        public bool Exists(string id)
        {
            return _set.Any(b => b.Id == id);
        }

        public void Delete(string id)
        {
            DeleteById(id);
        }
    }
}
