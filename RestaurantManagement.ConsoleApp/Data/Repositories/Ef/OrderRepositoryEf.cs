using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class OrderRepositoryEf : EfRepository<Order>, IOrderRepository
    {
        public OrderRepositoryEf(RestaurantDbContext db) : base(db) { }

        public IEnumerable<Order> GetByTableId(string tableId)
        {
            return _set.Where(o => o.TableId == tableId).ToList();
        }

        public IEnumerable<Order> GetByStatus(OrderStatus status)
        {
            return _set.Where(o => o.Status == status).ToList();
        }

        public IEnumerable<Order> GetByDate(DateTime date)
        {
            var d = date.Date;
            return _set.Where(o => o.OrderTime.Date == d).ToList();
        }

        public IEnumerable<Order> GetByServerId(string serverId)
        {
            return _set.Where(o => o.ServerId == serverId).ToList();
        }

        public bool Exists(string id)
        {
            return _set.Any(o => o.Id == id);
        }

        public void Delete(string id)
        {
            DeleteById(id);
        }
    }
}
