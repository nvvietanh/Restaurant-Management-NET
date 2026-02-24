namespace RestaurantManagementApp.Application.DTOs.Payments
{
    public class PaymentMethodDto
    {
        public Guid Id { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public string? Provider { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreatePaymentMethodDto
    {
        public string PaymentMethodName { get; set; } = string.Empty;
        public string? Provider { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdatePaymentMethodDto
    {
        public Guid Id { get; set; }
        public string PaymentMethodName { get; set; } = string.Empty;
        public string? Provider { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
