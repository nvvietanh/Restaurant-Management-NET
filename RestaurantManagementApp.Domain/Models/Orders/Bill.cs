using System;
using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    /// <summary>
    /// Lớp đại diện cho hóa đơn bao gồm các dòng chi tiết và trạng thái thanh toán.
    /// </summary>
    public class Bill : BaseModel
    {
        // Mã số hóa đơn
        public string? BillNumber { get; set; }

        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        // Tổng tiền phải trả (doanh thu) - lưu snapshot khi tạo bill
        public decimal TotalAmount { get; set; }

        // Số tiền đã thanh toán (tính bằng các PaymentLine)
        public decimal PaidAmount { get; set; }

        // Trạng thái: Unpaid, PartiallyPaid, Paid
        public string? Status { get; set; }

        // Các dòng chi tiết của bill (mỗi dòng tương ứng 1 dòng món / dịch vụ (item) được order (OrderItem))
        public ICollection<BillLine> Lines { get; set; } = new List<BillLine>();
    }
}

