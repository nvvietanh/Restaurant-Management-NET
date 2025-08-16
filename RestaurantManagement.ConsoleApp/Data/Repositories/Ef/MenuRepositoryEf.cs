using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class MenuRepositoryEf : EfRepository<MenuItem>, IMenuRepository
    {
        public MenuRepositoryEf(RestaurantDbContext db) : base(db) { }

        // Items
        public IEnumerable<MenuItem> GetAllItems() => _set.ToList();
        public MenuItem GetItemById(string id) => _set.FirstOrDefault(i => i.Id == id);
        public IEnumerable<MenuItem> GetItemsByCategory(string categoryId) => _set.Where(i => i.CategoryId == categoryId).ToList();
        public IEnumerable<MenuItem> GetActiveItems() => _set.Where(i => i.IsActive).ToList();
        public void AddItem(MenuItem item) => Add(item);
        public void UpdateItem(MenuItem item) => Update(item);
        public void DeleteItem(string id) => DeleteById(id);
        public bool ItemExists(string id) => _set.Any(i => i.Id == id);

        // Categories
        private IQueryable<MenuCategory> Categories => _db.Set<MenuCategory>();
        public IEnumerable<MenuCategory> GetAllCategories() => Categories.ToList();
        public MenuCategory GetCategoryById(string id) => Categories.FirstOrDefault(c => c.Id == id);
        public IEnumerable<MenuCategory> GetActiveCategories() => Categories.Where(c => c.IsActive).ToList();
        public void AddCategory(MenuCategory category) { _db.Set<MenuCategory>().Add(category); _db.SaveChanges(); }
        public void UpdateCategory(MenuCategory category) { _db.Set<MenuCategory>().Update(category); _db.SaveChanges(); }
        public void DeleteCategory(string id) { var c = GetCategoryById(id); if (c != null) { _db.Set<MenuCategory>().Remove(c); _db.SaveChanges(); } }
        public bool CategoryExists(string id) => Categories.Any(c => c.Id == id);
    }
}
