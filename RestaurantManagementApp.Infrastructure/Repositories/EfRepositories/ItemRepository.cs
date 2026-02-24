using Microsoft.EntityFrameworkCore;
using RestaurantManagementApp.Domain.Models.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Infrastructure.Data;

namespace RestaurantManagementApp.Infrastructure.Repositories.EfRepositories
{
    public class ItemRepository : Repository<Item>, IItemRepository
    {
        public ItemRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Item?> GetItemWithCategoriesAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.Categories)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Item?> GetItemWithPricesAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.Prices)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Item?> GetItemWithCategoriesAndPricesAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.Categories)
                .Include(i => i.Prices)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<Item?> GetItemWithAllDetailsAsync(Guid id)
        {
            return await _context.Items
                .Include(i => i.Categories)
                .Include(i => i.Prices)
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task<IEnumerable<Item>> GetItemsByCategoryAsync(Guid categoryId)
        {
            return await _context.Items
                .Where(i => i.Categories.Any(c => c.Id == categoryId))
                .Include(i => i.Categories)
                .ToListAsync();
        }

        public async Task<IEnumerable<Item>> GetActiveItemsAsync()
        {
            return await _context.Items
                .Where(i => i.IsActive)
                .Include(i => i.Categories)
                .OrderBy(i => i.ItemName)
                .ToListAsync();
        }

        public async Task<bool> ItemExistsByCodeAsync(string itemCode, Guid? excludeId = null)
        {
            var query = _context.Items.Where(i => i.ItemCode == itemCode);
            
            if (excludeId.HasValue)
            {
                query = query.Where(i => i.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> ItemExistsByNameAsync(string itemName, Guid? excludeId = null)
        {
            var query = _context.Items.Where(i => i.ItemName == itemName);
            
            if (excludeId.HasValue)
            {
                query = query.Where(i => i.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }
    }
}
