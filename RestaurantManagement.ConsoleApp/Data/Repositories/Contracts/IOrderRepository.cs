using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface cho Order
    /// </summary>
    internal interface IOrderRepository
    {
        IEnumerable<Order> GetAll();
        Order GetById(string id);
        IEnumerable<Order> GetByTableId(string tableId);
        IEnumerable<Order> GetByStatus(OrderStatus status);
        IEnumerable<Order> GetByDate(DateTime date);
        IEnumerable<Order> GetByServerId(string serverId);
        void Add(Order order);
        void Update(Order order);
        void Delete(string id);
        bool Exists(string id);
    }
}