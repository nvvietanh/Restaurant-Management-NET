using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface for managing menu categories.
    /// </summary>
    internal interface IMenuRepository
    {
        // Menu Items
        IEnumerable<MenuItem> GetAllItems();
        MenuItem GetItemById(string id);
        IEnumerable<MenuItem> GetItemsByCategory(string categoryId);
        IEnumerable<MenuItem> GetActiveItems();
        void AddItem(MenuItem item);
        void UpdateItem(MenuItem item);
        void DeleteItem(string id);
        bool ItemExists(string id);

        // Categories
        IEnumerable<MenuCategory> GetAllCategories();
        MenuCategory GetCategoryById(string id);
        IEnumerable<MenuCategory> GetActiveCategories();
        void AddCategory(MenuCategory category);
        void UpdateCategory(MenuCategory category);
        void DeleteCategory(string id);
        bool CategoryExists(string id);
    }
}