using RestaurantManagementApp.Domain.Models.Catalog;

namespace RestaurantManagementApp.Domain.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for Item entity
    /// </summary>
    public interface IItemRepository : IRepository<Item>
    {
        Task<Item?> GetItemWithCategoriesAsync(Guid id);
        Task<Item?> GetItemWithPricesAsync(Guid id);
        Task<Item?> GetItemWithCategoriesAndPricesAsync(Guid id);
        Task<Item?> GetItemWithAllDetailsAsync(Guid id);
        Task<IEnumerable<Item>> GetItemsByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Item>> GetActiveItemsAsync();
        Task<bool> ItemExistsByCodeAsync(string itemCode, Guid? excludeId = null);
        Task<bool> ItemExistsByNameAsync(string itemName, Guid? excludeId = null);
    }
}
