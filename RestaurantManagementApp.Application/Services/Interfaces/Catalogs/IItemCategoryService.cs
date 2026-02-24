using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Application.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Application.Services.Interfaces.Catalogs
{
    public interface IItemCategoryService
    {
        Task<IEnumerable<ItemCategoryDto>> GetAllAsync();
        Task<PagedResult<ItemCategoryDto>> GetPagedAsync(int page, int pageSize);
        Task<ItemCategoryDto?> GetByIdAsync(Guid Id);
        Task<ItemCategoryDto> CreateAsync(CreateItemCategoryDto dto);
        Task<ItemCategoryDto> UpdateAsync(UpdateItemCategoryDto dto);
        Task<bool> DeleteAsync(Guid Id);
    }
}
