using System;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents an item in a restaurant order.
    /// </summary>
    public class OrderItem
    {
        public string Id { get; set; }
        public string OrderId { get; set; }
        public string MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public string SpecialInstructions { get; set; } = string.Empty;
        public OrderStatus Status { get; set; }
        public DateTime CreatedTime { get; set; }
        public DateTime? CompletedTime { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;

        public OrderItem()
        {
            Id = Guid.NewGuid().ToString();
            CreatedTime = DateTime.Now;
            Status = OrderStatus.Pending;
        }

        public OrderItem(string menuItemId, string menuItemName, int quantity, decimal unitPrice)
        {
            Id = Guid.NewGuid().ToString();
            MenuItemId = menuItemId;
            MenuItemName = menuItemName;
            Quantity = quantity;
            UnitPrice = unitPrice;
            CreatedTime = DateTime.Now;
            Status = OrderStatus.Pending;
        }

        public void UpdateStatus(OrderStatus newStatus)
        {
            Status = newStatus;
            if (newStatus == OrderStatus.Served || newStatus == OrderStatus.Completed)
            {
                CompletedTime = DateTime.Now;
            }
        }
    }
}