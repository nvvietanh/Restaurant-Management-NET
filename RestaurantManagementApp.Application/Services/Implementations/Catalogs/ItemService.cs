using Microsoft.EntityFrameworkCore;
using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Application.DTOs.Common;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Domain.Models.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.Application.Services.Implementations.Catalogs
{
    public class ItemService : IItemService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ItemService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
        }

        public async Task<IEnumerable<ItemDto>> GetAllAsync()
        {
            var items = await _unitOfWork.Items.GetAllAsync();
            var itemsList = items.ToList();

            var result = new List<ItemDto>();
            foreach (var item in itemsList)
            {
                var itemWithDetails = await _unitOfWork.Items.GetItemWithCategoriesAndPricesAsync(item.Id);
                result.Add(await MapToDtoAsync(itemWithDetails!));
            }
            return result;
        }

        public async Task<PagedResult<ItemDto>> GetPagedAsync(int page, int pageSize)
        {
            var (items, totalCount) = await _unitOfWork.Items.GetPagedAsync(page, pageSize);
            var itemsList = items.ToList();

            var result = new List<ItemDto>();
            foreach (var item in itemsList)
            {
                var itemWithDetails = await _unitOfWork.Items.GetItemWithCategoriesAndPricesAsync(item.Id);
                result.Add(await MapToDtoAsync(itemWithDetails!));
            }

            return new PagedResult<ItemDto>
            {
                Items = result,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ItemDto?> GetByIdAsync(Guid id)
        {
            var item = await _unitOfWork.Items.GetItemWithCategoriesAndPricesAsync(id);
            return item == null ? null : await MapToDtoAsync(item);
        }

        public async Task<ItemDto> CreateAsync(CreateItemDto dto)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(dto.ItemCode))
                throw new ArgumentException("Item code is required");

            if (string.IsNullOrWhiteSpace(dto.ItemName))
                throw new ArgumentException("Item name is required");

            if (await _unitOfWork.Items.ItemExistsByCodeAsync(dto.ItemCode))
                throw new InvalidOperationException($"Item code '{dto.ItemCode}' already exists");

            if (await _unitOfWork.Items.ItemExistsByNameAsync(dto.ItemName))
                throw new InvalidOperationException($"Item '{dto.ItemName}' already exists");

            var entity = new Item
            {
                ItemCode = dto.ItemCode.ToUpper().Trim(),
                ItemName = dto.ItemName.Trim(),
                Description = dto.Description?.Trim() ?? string.Empty,
                IsActive = dto.IsActive
            };

            // Add categories
            if (dto.CategoryIds?.Any() == true)
            {
                foreach (var categoryId in dto.CategoryIds)
                {
                    var category = await _unitOfWork.ItemCategories.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        entity.Categories.Add(category);
                    }
                }
            }

            await _unitOfWork.Items.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return await MapToDtoAsync(entity);
        }

        public async Task<ItemDto> UpdateAsync(UpdateItemDto dto)
        {
            var entity = await _unitOfWork.Items.GetItemWithCategoriesAndPricesAsync(dto.Id);
            if (entity == null)
                throw new KeyNotFoundException($"Item {dto.Id} not found");

            // Check duplicate code
            if (await _unitOfWork.Items.ItemExistsByCodeAsync(dto.ItemCode, dto.Id))
                throw new InvalidOperationException($"Item code '{dto.ItemCode}' already exists");

            // Check duplicate name
            if (await _unitOfWork.Items.ItemExistsByNameAsync(dto.ItemName, dto.Id))
                throw new InvalidOperationException($"Item '{dto.ItemName}' already exists");

            entity.ItemCode = dto.ItemCode.ToUpper().Trim();
            entity.ItemName = dto.ItemName.Trim();
            entity.Description = dto.Description?.Trim() ?? string.Empty;
            entity.IsActive = dto.IsActive;

            // Update categories
            entity.Categories.Clear();
            if (dto.CategoryIds?.Any() == true)
            {
                foreach (var categoryId in dto.CategoryIds)
                {
                    var category = await _unitOfWork.ItemCategories.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        entity.Categories.Add(category);
                    }
                }
            }

            await _unitOfWork.Items.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return await MapToDtoAsync(entity);
        }

        public async Task<ItemDto> UpdateCategoriesAsync(Guid id, List<Guid> categoryIds)
        {
            var entity = await _unitOfWork.Items.GetItemWithCategoriesAndPricesAsync(id);
            if (entity == null)
                throw new KeyNotFoundException($"Item {id} not found");

            entity.Categories.Clear();
            if (categoryIds?.Count > 0)
            {
                foreach (var categoryId in categoryIds)
                {
                    var category = await _unitOfWork.ItemCategories.GetByIdAsync(categoryId);
                    if (category != null)
                    {
                        entity.Categories.Add(category);
                    }
                }
            }

            await _unitOfWork.Items.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return await MapToDtoAsync(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            // Check if item has prices or orders
            var item = await _unitOfWork.Items.GetItemWithPricesAsync(id);
            if (item?.Prices?.Any() == true)
            {
                throw new InvalidOperationException("Cannot delete item that has price history");
            }

            await _unitOfWork.Items.DeleteByIdAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static Task<ItemDto> MapToDtoAsync(Item entity)
        {
            // Get active price with latest EffectiveFrom (not in future)
            var now = DateTime.Now;
            var currentPrice = entity.Prices?
                .Where(p => p.IsActive && 
                        (p.EffectiveFrom == null || p.EffectiveFrom <= now) &&
                        (p.EffectiveTo == null || p.EffectiveTo >= now))
                .OrderByDescending(p => p.EffectiveFrom ?? DateTime.MinValue)
                .FirstOrDefault();

            return Task.FromResult(new ItemDto
            {
                Id = entity.Id,
                ItemCode = entity.ItemCode,
                ItemName = entity.ItemName,
                Description = entity.Description,
                IsActive = entity.IsActive,
                CategoryIds = entity.Categories?.Select(c => c.Id).ToList() ?? new List<Guid>(),
                CategoryNames = entity.Categories?.Select(c => c.ItemCategoryName).ToList() ?? new List<string>(),
                CurrentPrice = currentPrice?.Price,
                CurrentPriceEffectiveFrom = currentPrice?.EffectiveFrom,
                Currency = currentPrice?.Currency
            });
        }
    }
}
