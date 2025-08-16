using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Service for managing menu items and categories in a restaurant management system.
    /// </summary>
    internal interface IMenuService
    {
        // Menu items
        List<MenuItem> GetAllMenuItems();
        MenuItem GetMenuItemById(string id);
        List<MenuItem> GetMenuItemsByCategory(string categoryId);
        List<MenuItem> GetActiveMenuItems();
        MenuItem CreateMenuItem(MenuItem item);
        void UpdateMenuItem(MenuItem item);
        void DeactivateMenuItem(string id);
        void DeleteMenuItem(string id);

        // Categories
        List<MenuCategory> GetAllCategories();
        MenuCategory GetCategoryById(string id);
        List<MenuCategory> GetActiveCategories();
        MenuCategory CreateCategory(MenuCategory category);
        void UpdateCategory(MenuCategory category);
        void DeactivateCategory(string id);
        void DeleteCategory(string id);
    }
}