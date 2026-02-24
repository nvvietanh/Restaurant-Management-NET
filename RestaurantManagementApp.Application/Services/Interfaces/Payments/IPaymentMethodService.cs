using RestaurantManagementApp.Application.DTOs.Payments;

namespace RestaurantManagementApp.Application.Services.Interfaces.Payments
{
    public interface IPaymentMethodService
    {
        Task<IEnumerable<PaymentMethodDto>> GetAllAsync();
        Task<PaymentMethodDto?> GetByIdAsync(Guid Id);
        Task<PaymentMethodDto> CreateAsync(CreatePaymentMethodDto dto);
        Task<PaymentMethodDto> UpdateAsync(UpdatePaymentMethodDto dto);
        Task<bool> DeleteAsync(Guid Id);
    }
}
