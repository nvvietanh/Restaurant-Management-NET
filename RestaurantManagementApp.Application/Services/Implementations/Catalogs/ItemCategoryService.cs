using Microsoft.EntityFrameworkCore;
using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Application.DTOs.Common;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Domain.Models.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.Application.Services.Implementations.Catalogs
{
    public class ItemCategoryService : IItemCategoryService
    {
        private readonly IItemCategoryRepository _repository;

        public ItemCategoryService(IItemCategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<ItemCategoryDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllWithParentAsync();
            return categories.Select(MapToDto);
        }

        public async Task<PagedResult<ItemCategoryDto>> GetPagedAsync(int page, int pageSize)
        {
            var (items, totalCount) = await _repository.GetPagedAsync(page, pageSize);
            return new PagedResult<ItemCategoryDto>
            {
                Items = items.Select(MapToDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ItemCategoryDto?> GetByIdAsync(Guid id)
        {
            var category = await _repository.GetByIdAsync(id);
            return category == null ? null : MapToDto(category);
        }

        public async Task<ItemCategoryDto> CreateAsync(CreateItemCategoryDto dto)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(dto.ItemCategoryCode))
                throw new ArgumentException("Category code is required");
                
            if (string.IsNullOrWhiteSpace(dto.ItemCategoryName))
                throw new ArgumentException("Category name is required");

            if (await _repository.CategoryExistsByNameAsync(dto.ItemCategoryName))
                throw new InvalidOperationException($"Category '{dto.ItemCategoryName}' already exists");

            var entity = new ItemCategory
            {
                ItemCategoryCode = dto.ItemCategoryCode.Trim().ToUpper(),
                ItemCategoryName = dto.ItemCategoryName.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                IsActive = dto.IsActive,
                ParentCategoryId = dto.ParentCategoryId
            };

            await _repository.AddAsync(entity);
            return MapToDto(entity);
        }

        public async Task<ItemCategoryDto> UpdateAsync(UpdateItemCategoryDto dto)
        {
            var entity = await _repository.GetByIdAsync(dto.Id);
            if (entity == null)
                throw new KeyNotFoundException($"Category {dto.Id} not found");

            // Check duplicate name
            if (await _repository.CategoryExistsByNameAsync(dto.ItemCategoryName, dto.Id))
                throw new InvalidOperationException($"Category '{dto.ItemCategoryName}' already exists");

            entity.ItemCategoryCode = dto.ItemCategoryCode.Trim().ToUpper();
            entity.ItemCategoryName = dto.ItemCategoryName.Trim();
            entity.Description = dto.Description?.Trim() ?? string.Empty;
            entity.IsActive = dto.IsActive;
            entity.ParentCategoryId = dto.ParentCategoryId;

            await _repository.UpdateAsync(entity);
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            // Check if has child categories
            if (await _repository.HasChildCategoriesAsync(id))
                throw new InvalidOperationException("Cannot delete category that has sub-categories");

            // Check if has items
            var category = await _repository.GetCategoryWithItemsAsync(id);
            if (category?.Items?.Any() == true)
                throw new InvalidOperationException("Cannot delete category that has items");

            await _repository.DeleteByIdAsync(id);
            return true;
        }

        private static ItemCategoryDto MapToDto(ItemCategory entity)
        {
            return new ItemCategoryDto
            {
                Id = entity.Id,
                ItemCategoryCode = entity.ItemCategoryCode,
                ItemCategoryName = entity.ItemCategoryName,
                Description = entity.Description,
                IsActive = entity.IsActive,
                ParentCategoryId = entity.ParentCategoryId,
                ParentCategoryName = entity.ParentCategory?.ItemCategoryName
            };
        }

        private static string GenerateCategoryCode(string name)
        {
            // Simple code generation
            var code = new string(name.Where(char.IsLetterOrDigit).Take(10).ToArray()).ToUpper();
            return string.IsNullOrEmpty(code) ? "CAT" : code;
        }
    }
}
