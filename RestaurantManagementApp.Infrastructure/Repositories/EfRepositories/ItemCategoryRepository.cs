using Microsoft.EntityFrameworkCore;
using RestaurantManagementApp.Domain.Models.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Infrastructure.Data;

namespace RestaurantManagementApp.Infrastructure.Repositories.EfRepositories
{
    public class ItemCategoryRepository : Repository<ItemCategory>, IItemCategoryRepository
    {
        public ItemCategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ItemCategory>> GetAllWithParentAsync()
        {
            return await _context.ItemCategories
                .Include(c => c.ParentCategory)
                .OrderBy(c => c.ItemCategoryName)
                .ToListAsync();
        }

        public async Task<ItemCategory?> GetCategoryWithItemsAsync(Guid id)
        {
            return await _context.ItemCategories
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<ItemCategory?> GetCategoryWithParentAsync(Guid id)
        {
            return await _context.ItemCategories
                .Include(c => c.ParentCategory)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<ItemCategory>> GetRootCategoriesAsync()
        {
            return await _context.ItemCategories
                .Where(c => c.ParentCategoryId == null)
                .OrderBy(c => c.ItemCategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<ItemCategory>> GetSubCategoriesAsync(Guid parentId)
        {
            return await _context.ItemCategories
                .Where(c => c.ParentCategoryId == parentId)
                .OrderBy(c => c.ItemCategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<ItemCategory>> GetActiveCategoriesAsync()
        {
            return await _context.ItemCategories
                .Where(c => c.IsActive)
                .OrderBy(c => c.ItemCategoryName)
                .ToListAsync();
        }

        public async Task<bool> CategoryExistsByNameAsync(string categoryName, Guid? excludeId = null)
        {
            var query = _context.ItemCategories.Where(c => c.ItemCategoryName == categoryName);
            
            if (excludeId.HasValue)
            {
                query = query.Where(c => c.Id != excludeId.Value);
            }

            return await query.AnyAsync();
        }

        public async Task<bool> HasChildCategoriesAsync(Guid categoryId)
        {
            return await _context.ItemCategories
                .AnyAsync(c => c.ParentCategoryId == categoryId);
        }
    }
}
