using System;
using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Payments
{
    /// <summary>
    /// Lớp đại diện cho một lần thanh toán, có thể áp dụng cho một hoặc nhiều hoá đơn.
    /// </summary>
    public class Payment : BaseModel
    {
        public DateTime PaidAt { get; set; } = DateTime.UtcNow;

        // Tổng số tiền thanh toán
        public decimal Amount { get; set; }

        // Phương thức thanh toán được sử dụng
        public Guid PaymentMethodId { get; set; }
        public PaymentMethod PaymentMethod { get; set; } = null!;

        // lưu provider reference (transaction id) (thanh toán điện tử)
        public string? ExternalReference { get; set; }

        public ICollection<PaymentLine> Lines { get; set; } = new List<PaymentLine>();
    }
}
