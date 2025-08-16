using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository cho qu?n l� Order
    /// </summary>
    internal class OrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();

        public IEnumerable<Order> GetAll()
        {
            return new List<Order>(_orders);
        }

        public Order GetById(string id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public IEnumerable<Order> GetByTableId(string tableId)
        {
            return _orders.Where(o => o.TableId == tableId).ToList();
        }

        public IEnumerable<Order> GetByStatus(OrderStatus status)
        {
            return _orders.Where(o => o.Status == status).ToList();
        }

        public IEnumerable<Order> GetByDate(DateTime date)
        {
            return _orders.Where(o => o.OrderTime.Date == date.Date).ToList();
        }

        public IEnumerable<Order> GetByServerId(string serverId)
        {
            return _orders.Where(o => o.ServerId == serverId).ToList();
        }

        public void Add(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            _orders.Add(order);
        }

        public void Update(Order order)
        {
            if (order == null)
                throw new ArgumentNullException(nameof(order));

            int index = _orders.FindIndex(o => o.Id == order.Id);
            if (index >= 0)
                _orders[index] = order;
        }

        public void Delete(string id)
        {
            var order = GetById(id);
            if (order != null)
                _orders.Remove(order);
        }

        public bool Exists(string id)
        {
            return _orders.Any(o => o.Id == id);
        }
    }
}