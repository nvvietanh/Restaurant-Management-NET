using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Application.Services.Interfaces.Catalogs
{
    public interface IItemPriceService
    {
        Task<IEnumerable<ItemPriceDto>> GetByItemAsync(Guid itemId);
        Task<PagedResult<ItemPriceDto>> GetByItemPagedAsync(Guid itemId, int page, int pageSize);
        Task<ItemPriceDto?> GetByIdAsync(Guid Id);
        Task<ItemPriceDto> CreateAsync(CreateItemPriceDto dto);
        Task<ItemPriceDto> UpdateAsync(UpdateItemPriceDto dto);
        Task<bool> DeleteAsync(Guid Id);
    }
}
