namespace RestaurantManagementApp.Domain.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync();

        IItemRepository Items { get; }
        IItemCategoryRepository ItemCategories { get; }
        IItemPriceRepository ItemPrices { get; }
    }
}
