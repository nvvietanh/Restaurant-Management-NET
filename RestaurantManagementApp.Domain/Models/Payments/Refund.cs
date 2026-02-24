using System;

namespace RestaurantManagementApp.Domain.Models.Payments
{
    /// <summary>
    /// Lớp đại diện cho một giao dịch hoàn tiền (refund) cho một lần thanh toán.
    /// </summary>
    public class Refund : BaseModel
    {
        public Guid PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;

        public decimal Amount { get; set; }
        public DateTime RefundedAt { get; set; } = DateTime.UtcNow;
        public string? Reason { get; set; }
        public string? ExternalReference { get; set; }
    }
}
