using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Application.Services.Interfaces.Catalogs
{
    public interface IItemService
    {
        Task<IEnumerable<ItemDto>> GetAllAsync();
        Task<PagedResult<ItemDto>> GetPagedAsync(int page, int pageSize);
        Task<ItemDto?> GetByIdAsync(Guid Id);
        Task<ItemDto> CreateAsync(CreateItemDto dto);
        Task<ItemDto> UpdateAsync(UpdateItemDto dto);
        Task<ItemDto> UpdateCategoriesAsync(Guid id, List<Guid> categoryIds);
        Task<bool> DeleteAsync(Guid Id);
    }
}
