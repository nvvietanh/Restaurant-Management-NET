namespace RestaurantManagementApp.Domain.Models.Payments
{
    /// <summary>
    /// Lớp đại diện cho phương thức thanh toán (eg. Cash, Card,...).
    /// </summary>
    public class PaymentMethod : BaseModel
    {
        public string PaymentMethodName { get; set; } = null!;
        public string? Provider { get; set; }
    }
}
