using System;
using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho phiếu kiểm kê kho.
    /// </summary>
    public class InventoryCount : BaseModel
    {
        // Thời điểm thực hiện kiểm kê
        public DateTime CountedAt { get; set; } = DateTime.UtcNow;

        // Các dòng kiểm kê chi tiết
        public ICollection<InventoryCountLine> Lines { get; set; } = new List<InventoryCountLine>();
    }
}
