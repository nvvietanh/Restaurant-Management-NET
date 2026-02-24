using Microsoft.EntityFrameworkCore;
using RestaurantManagementApp.Domain.Models.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Infrastructure.Data;

namespace RestaurantManagementApp.Infrastructure.Repositories.EfRepositories
{
    public class ItemPriceRepository : Repository<ItemPrice>, IItemPriceRepository
    {
        public ItemPriceRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ItemPrice>> GetPricesByItemIdAsync(Guid itemId)
        {
            return await _context.ItemPrices
                .Where(p => p.ItemId == itemId)
                .OrderByDescending(p => p.EffectiveFrom)
                .ToListAsync();
        }

        public async Task<IEnumerable<ItemPrice>> GetActivePricesByItemIdAsync(Guid itemId)
        {
            return await _context.ItemPrices
                .Where(p => p.ItemId == itemId && p.IsActive)
                .OrderByDescending(p => p.EffectiveFrom)
                .ToListAsync();
        }

        public async Task<ItemPrice?> GetCurrentPriceAsync(Guid itemId, string? priceType = null)
        {
            var now = DateTime.UtcNow;
            var query = _context.ItemPrices
                .Where(p => p.ItemId == itemId && p.IsActive);

            if (!string.IsNullOrEmpty(priceType))
            {
                query = query.Where(p => p.PriceType == priceType);
            }

            // Get price that is currently effective
            query = query.Where(p => 
                (p.EffectiveFrom == null || p.EffectiveFrom <= now) &&
                (p.EffectiveTo == null || p.EffectiveTo >= now));

            return await query
                .OrderByDescending(p => p.EffectiveFrom)
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<ItemPrice>> GetPricesByTypeAsync(string priceType)
        {
            return await _context.ItemPrices
                .Where(p => p.PriceType == priceType && p.IsActive)
                .Include(p => p.Item)
                .OrderBy(p => p.Item.ItemName)
                .ToListAsync();
        }

        public async Task<IEnumerable<ItemPrice>> GetPricesInDateRangeAsync(DateTime? from, DateTime? to)
        {
            var query = _context.ItemPrices.AsQueryable();

            if (from.HasValue)
            {
                query = query.Where(p => p.EffectiveFrom == null || p.EffectiveFrom >= from.Value);
            }

            if (to.HasValue)
            {
                query = query.Where(p => p.EffectiveTo == null || p.EffectiveTo <= to.Value);
            }

            return await query
                .Include(p => p.Item)
                .OrderBy(p => p.Item.ItemName)
                .ThenBy(p => p.EffectiveFrom)
                .ToListAsync();
        }
    }
}
