using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Service cho qu?n l� ??n h�ng
    /// </summary>
    internal class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMenuRepository _menuRepository;
        private readonly ITableRepository _tableRepository;

        public OrderService(
            IOrderRepository orderRepository,
            IMenuRepository menuRepository,
            ITableRepository tableRepository)
        {
            _orderRepository = orderRepository ?? throw new ArgumentNullException(nameof(orderRepository));
            _menuRepository = menuRepository ?? throw new ArgumentNullException(nameof(menuRepository));
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
        }

        public List<Order> GetAllOrders()
        {
            return _orderRepository.GetAll().ToList();
        }

        public Order GetOrderById(string id)
        {
            return _orderRepository.GetById(id);
        }

        public List<Order> GetOrdersByTable(string tableId)
        {
            return _orderRepository.GetByTableId(tableId).ToList();
        }

        public List<Order> GetOrdersByStatus(OrderStatus status)
        {
            return _orderRepository.GetByStatus(status).ToList();
        }

        public List<Order> GetOrdersByDate(DateTime date)
        {
            return _orderRepository.GetByDate(date).ToList();
        }

        public List<Order> GetOrdersByServer(string serverId)
        {
            return _orderRepository.GetByServerId(serverId).ToList();
        }

        public Order CreateOrder(string tableId, string serverId)
        {
            // Validate table exists
            if (!_tableRepository.Exists(tableId))
                throw new InvalidOperationException($"Table with ID {tableId} not found");

            var table = _tableRepository.GetById(tableId);
            
            // Check if table is available for ordering
            if (table.Status != TableStatus.Occupied && table.Status != TableStatus.Reserved)
            {
                table.ChangeStatus(TableStatus.Occupied);
                _tableRepository.Update(table);
            }

            var order = new Order(tableId, serverId);
            _orderRepository.Add(order);
            return order;
        }

        public OrderItem AddOrderItem(string orderId, string menuItemId, string menuItemName, int quantity, decimal unitPrice)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            // Create order item
            var orderItem = new OrderItem(menuItemId, menuItemName, quantity, unitPrice);
            orderItem.OrderId = orderId;
            
            // Add to order
            order.AddItem(orderItem);
            _orderRepository.Update(order);

            return orderItem;
        }

        public void RemoveOrderItem(string orderId, string itemId)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            order.RemoveItem(itemId);
            _orderRepository.Update(order);
        }

        public void UpdateOrderItemStatus(string orderId, string itemId, OrderStatus status)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            var item = order.Items.FirstOrDefault(i => i.Id == itemId);
            if (item == null)
                throw new InvalidOperationException($"Order item with ID {itemId} not found in order {orderId}");

            item.UpdateStatus(status);
            _orderRepository.Update(order);
            
            // If all items are completed/delivered, update the order status
            if (status == OrderStatus.Served && order.Items.All(i => i.Status == OrderStatus.Served))
            {
                order.UpdateStatus(OrderStatus.Served);
                _orderRepository.Update(order);
            }
        }

        public void UpdateOrderStatus(string orderId, OrderStatus status)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            order.UpdateStatus(status);
            
            // When the order is set to InKitchen, update all pending items
            if (status == OrderStatus.InKitchen)
            {
                foreach (var item in order.Items.Where(i => i.Status == OrderStatus.Pending))
                {
                    item.UpdateStatus(OrderStatus.InKitchen);
                }
            }
            
            _orderRepository.Update(order);
        }

        public decimal CalculateOrderTotal(string orderId)
        {
            var order = _orderRepository.GetById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            return order.TotalAmount;
        }
    }
}