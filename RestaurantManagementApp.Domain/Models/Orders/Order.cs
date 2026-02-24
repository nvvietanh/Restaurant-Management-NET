using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    /// <summary>
    /// Lớp đại diện cho đơn hàng.
    /// </summary>
    public class Order : BaseModel
    {
        // navigation property
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        public decimal TotalAmount => OrderItems.Sum(oi => oi.Total);
        public string? Note { get; set; }
        
        public Guid ReservationId { get; set; } // foreign key to Reservation (required)
        public int OrderStatus { get; set; }
    }
}
