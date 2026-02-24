namespace RestaurantManagementApp.Domain.Models.Payments
{
    /// <summary>
    /// Lớp đại diện cho một dòng thanh toán, liên kết một phần của Payment tới một Bill cụ thể.
    /// </summary>
    public class PaymentLine : BaseModel
    {
        public Guid PaymentId { get; set; }
        public Payment Payment { get; set; } = null!;

        // Tham chiếu tới Bill (nullable để hỗ trợ prepayment)
        public Guid? BillId { get; set; }

        // Số tiền được áp cho bill này (hoặc giữ nếu BillId == null)
        public decimal Amount { get; set; }
    }
}
