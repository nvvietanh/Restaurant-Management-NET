using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Application.DTOs.Common;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Domain.Models.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.Application.Services.Implementations.Catalogs
{
    public class ItemPriceService : IItemPriceService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ItemPriceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<ItemPriceDto>> GetByItemAsync(Guid itemId)
        {
            var prices = await _unitOfWork.ItemPrices.GetPricesByItemIdAsync(itemId);
            return prices.Select(MapToDto);
        }

        public async Task<PagedResult<ItemPriceDto>> GetByItemPagedAsync(Guid itemId, int page, int pageSize)
        {
            var allPrices = await _unitOfWork.ItemPrices.GetPricesByItemIdAsync(itemId);
            var pagedPrices = allPrices
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<ItemPriceDto>
            {
                Items = pagedPrices.Select(MapToDto).ToList(),
                TotalCount = allPrices.Count(),
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ItemPriceDto?> GetByIdAsync(Guid id)
        {
            var price = await _unitOfWork.ItemPrices.GetByIdAsync(id);
            return price == null ? null : MapToDto(price);
        }

        public async Task<ItemPriceDto> CreateAsync(CreateItemPriceDto dto)
        {
            // Validation
            if (dto.Price <= 0)
                throw new ArgumentException("Price must be greater than 0");

            // Check item exists
            var item = await _unitOfWork.Items.GetByIdAsync(dto.ItemId);
            if (item == null)
                throw new KeyNotFoundException($"Item {dto.ItemId} not found");

            var entity = new ItemPrice
            {
                ItemId = dto.ItemId,
                Price = dto.Price,
                Currency = dto.Currency,
                PriceType = dto.PriceType,
                EffectiveFrom = dto.EffectiveFrom,
                EffectiveTo = dto.EffectiveTo,
                IsActive = dto.IsActive
            };

            await _unitOfWork.ItemPrices.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(entity);
        }

        public async Task<ItemPriceDto> UpdateAsync(UpdateItemPriceDto dto)
        {
            var entity = await _unitOfWork.ItemPrices.GetByIdAsync(dto.Id);
            if (entity == null)
                throw new KeyNotFoundException($"Price {dto.Id} not found");

            // Validation
            if (dto.Price <= 0)
                throw new ArgumentException("Price must be greater than 0");

            entity.Price = dto.Price;
            entity.Currency = dto.Currency;
            entity.PriceType = dto.PriceType;
            entity.EffectiveFrom = dto.EffectiveFrom;
            entity.EffectiveTo = dto.EffectiveTo;
            entity.IsActive = dto.IsActive;

            await _unitOfWork.ItemPrices.UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            await _unitOfWork.ItemPrices.DeleteByIdAsync(id);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }

        private static ItemPriceDto MapToDto(ItemPrice entity)
        {
            return new ItemPriceDto
            {
                Id = entity.Id,
                ItemId = entity.ItemId,
                Price = entity.Price,
                Currency = entity.Currency,
                PriceType = entity.PriceType,
                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo,
                IsActive = entity.IsActive
            };
        }
    }
}
