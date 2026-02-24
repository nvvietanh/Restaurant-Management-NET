using RestaurantManagementApp.Domain.Models.Catalog;

namespace RestaurantManagementApp.Domain.Repositories.Interfaces
{
    /// <summary>
    /// Repository interface for ItemPrice entity
    /// </summary>
    public interface IItemPriceRepository : IRepository<ItemPrice>
    {
        Task<IEnumerable<ItemPrice>> GetPricesByItemIdAsync(Guid itemId);
        Task<IEnumerable<ItemPrice>> GetActivePricesByItemIdAsync(Guid itemId);
        Task<ItemPrice?> GetCurrentPriceAsync(Guid itemId, string? priceType = null);
        Task<IEnumerable<ItemPrice>> GetPricesByTypeAsync(string priceType);
        Task<IEnumerable<ItemPrice>> GetPricesInDateRangeAsync(DateTime? from, DateTime? to);
    }
}
