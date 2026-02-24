using RestaurantManagementApp.Domain.Models.Catalog;

namespace RestaurantManagementApp.Domain.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for ItemCategory entity
    /// </summary>
    public interface IItemCategoryRepository : IRepository<ItemCategory>
    {
        Task<IEnumerable<ItemCategory>> GetAllWithParentAsync();
        Task<ItemCategory?> GetCategoryWithItemsAsync(Guid id);
        Task<ItemCategory?> GetCategoryWithParentAsync(Guid id);
        Task<IEnumerable<ItemCategory>> GetRootCategoriesAsync();
        Task<IEnumerable<ItemCategory>> GetSubCategoriesAsync(Guid parentId);
        Task<IEnumerable<ItemCategory>> GetActiveCategoriesAsync();
        Task<bool> CategoryExistsByNameAsync(string categoryName, Guid? excludeId = null);
        Task<bool> HasChildCategoriesAsync(Guid categoryId);
    }
}
