using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents an order.
    /// </summary>
    public class Order
    {
        public string Id { get; set; }
        public string TableId { get; set; }
        public string ServerId { get; set; }  // Server/Waiter (Employee)
        public DateTime OrderTime { get; set; }
        public OrderStatus Status { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public string Notes { get; set; } = string.Empty;
        public DateTime? CompletedTime { get; set; }
        public decimal TotalAmount => Items.Sum(i => i.Quantity * i.UnitPrice);

        public Order()
        {
            Id = Guid.NewGuid().ToString();
            OrderTime = DateTime.Now;
            Status = OrderStatus.Pending;
        }

        public Order(string tableId, string serverId)
        {
            Id = Guid.NewGuid().ToString();
            TableId = tableId;
            ServerId = serverId;
            OrderTime = DateTime.Now;
            Status = OrderStatus.Pending;
        }

        public void AddItem(OrderItem item)
        {
            Items.Add(item);
        }

        public void RemoveItem(string itemId)
        {
            var item = Items.FirstOrDefault(i => i.Id == itemId);
            if (item != null)
            {
                Items.Remove(item);
            }
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            if (newStatus == OrderStatus.Completed)
            {
                CompletedTime = DateTime.Now;
            }
        }
    }
}