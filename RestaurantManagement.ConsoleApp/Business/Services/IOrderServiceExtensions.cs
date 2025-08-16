using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Extensions for IOrderService
    /// </summary>
    internal static class IOrderServiceExtensions
    {
        /// <summary>
        /// Updates an order item within an order
        /// </summary>
        public static void UpdateOrderItem(this IOrderService orderService, string orderId, OrderItem updatedItem)
        {
            var order = orderService.GetOrderById(orderId);
            if (order == null)
                throw new InvalidOperationException($"Order with ID {orderId} not found");

            var existingItem = order.Items.Find(i => i.Id == updatedItem.Id);
            if (existingItem == null)
                throw new InvalidOperationException($"Order item with ID {updatedItem.Id} not found in order {orderId}");

            // Update item properties
            var index = order.Items.IndexOf(existingItem);
            order.Items[index] = updatedItem;
        }
    }
}