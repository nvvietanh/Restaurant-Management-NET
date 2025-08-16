using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Service for managing orders in a restaurant management system.
    /// </summary>
    internal interface IOrderService
    {
        List<Order> GetAllOrders();
        Order GetOrderById(string id);
        List<Order> GetOrdersByTable(string tableId);
        List<Order> GetOrdersByStatus(OrderStatus status);
        List<Order> GetOrdersByDate(DateTime date);
        List<Order> GetOrdersByServer(string serverId);
        Order CreateOrder(string tableId, string serverId);
        OrderItem AddOrderItem(string orderId, string menuItemId, string menuItemName, int quantity, decimal unitPrice);
        void RemoveOrderItem(string orderId, string itemId);
        void UpdateOrderItemStatus(string orderId, string itemId, OrderStatus status);
        void UpdateOrderStatus(string orderId, OrderStatus status);
        decimal CalculateOrderTotal(string orderId);
    }
}