using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RestaurantManagementApp.Domain.Models;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    /// <summary>
    /// Lớp đại diện cho thực thể liên kết giữa đặt chỗ (reservation) và bàn khi đặt chỗ trong nhà hàng.
    /// Quan hệ giữa bàn và đặt chỗ là N-N.
    /// </summary>
    public class TableReservation : BaseModel
    {
        public DateTime ReservationTime { get; set; }

        // FK tới Reservation
        public Guid? ReservationId { get; set; }
        public Reservation? Reservation { get; set; } = null!;

        // FK tới Table
        public Guid TableId { get; set; }
        public Table Table { get; set; } = null!;
    }
}
