using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Infrastructure.Data;

namespace RestaurantManagementApp.Infrastructure.Repositories.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public IItemRepository Items { get; }
        public IItemCategoryRepository ItemCategories { get; }
        public IItemPriceRepository ItemPrices { get; }

        public UnitOfWork(AppDbContext context, IItemRepository itemRepository, IItemCategoryRepository categoryRepository, IItemPriceRepository priceRepository)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            Items = itemRepository ?? throw new ArgumentNullException(nameof(itemRepository));
            ItemCategories = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
            ItemPrices = priceRepository ?? throw new ArgumentNullException(nameof(priceRepository));
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
