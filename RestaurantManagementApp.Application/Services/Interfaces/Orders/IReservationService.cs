using RestaurantManagementApp.Application.DTOs.Orders;
using RestaurantManagementApp.Application.DTOs.Common;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace RestaurantManagementApp.Application.Services.Interfaces.Orders
{
    public interface IReservationService
    {
        Task<ReservationHoldDto> CreateHoldAsync(CreateReservationHoldDto dto);
        Task<ReservationHoldResultDto> TryHoldTableAsync(Guid tableId, string sessionId, DateTime? holdStartTime = null);
        Task<ReservationDto> ConfirmHoldAsync(Guid holdId);
        Task ReleaseHoldAsync(Guid holdId);
        Task<bool> IsAvailableAsync(AvailabilityQueryDto query);
        Task<ReservationDto?> GetByIdAsync(Guid id);
        Task<PagedResult<ReservationDto>> GetPagedAsync(int page, int pageSize);
        Task CancelAsync(Guid id);
    }
}
