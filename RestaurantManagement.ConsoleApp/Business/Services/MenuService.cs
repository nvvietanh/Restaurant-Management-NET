using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Service cho qu?n l� th?c ??n
    /// </summary>
    internal class MenuService : IMenuService
    {
        private readonly IMenuRepository _menuRepository;

        public MenuService(IMenuRepository menuRepository)
        {
            _menuRepository = menuRepository ?? throw new ArgumentNullException(nameof(menuRepository));
        }

        #region Menu Items

        public List<MenuItem> GetAllMenuItems()
        {
            return _menuRepository.GetAllItems().ToList();
        }

        public MenuItem GetMenuItemById(string id)
        {
            return _menuRepository.GetItemById(id);
        }

        public List<MenuItem> GetMenuItemsByCategory(string categoryId)
        {
            return _menuRepository.GetItemsByCategory(categoryId).ToList();
        }

        public List<MenuItem> GetActiveMenuItems()
        {
            return _menuRepository.GetActiveItems().ToList();
        }

        public MenuItem CreateMenuItem(MenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (string.IsNullOrWhiteSpace(item.Name))
                throw new ArgumentException("Menu item name cannot be empty", nameof(item));

            if (item.Price < 0)
                throw new ArgumentException("Menu item price cannot be negative", nameof(item));

            if (!_menuRepository.CategoryExists(item.CategoryId))
                throw new InvalidOperationException($"Category with ID {item.CategoryId} not found");

            _menuRepository.AddItem(item);
            return item;
        }

        public void UpdateMenuItem(MenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            if (!_menuRepository.ItemExists(item.Id))
                throw new InvalidOperationException($"Menu item with ID {item.Id} not found");

            if (!_menuRepository.CategoryExists(item.CategoryId))
                throw new InvalidOperationException($"Category with ID {item.CategoryId} not found");

            _menuRepository.UpdateItem(item);
        }

        public void DeactivateMenuItem(string id)
        {
            var item = _menuRepository.GetItemById(id);
            if (item == null)
                throw new InvalidOperationException($"Menu item with ID {id} not found");

            item.IsActive = false;
            _menuRepository.UpdateItem(item);
        }

        public void DeleteMenuItem(string id)
        {
            if (!_menuRepository.ItemExists(id))
                throw new InvalidOperationException($"Menu item with ID {id} not found");

            _menuRepository.DeleteItem(id);
        }

        #endregion

        #region Categories

        public List<MenuCategory> GetAllCategories()
        {
            return _menuRepository.GetAllCategories().ToList();
        }

        public MenuCategory GetCategoryById(string id)
        {
            return _menuRepository.GetCategoryById(id);
        }

        public List<MenuCategory> GetActiveCategories()
        {
            return _menuRepository.GetActiveCategories().ToList();
        }

        public MenuCategory CreateCategory(MenuCategory category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            if (string.IsNullOrWhiteSpace(category.Name))
                throw new ArgumentException("Category name cannot be empty", nameof(category));

            _menuRepository.AddCategory(category);
            return category;
        }

        public void UpdateCategory(MenuCategory category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            if (!_menuRepository.CategoryExists(category.Id))
                throw new InvalidOperationException($"Category with ID {category.Id} not found");

            _menuRepository.UpdateCategory(category);
        }

        public void DeactivateCategory(string id)
        {
            var category = _menuRepository.GetCategoryById(id);
            if (category == null)
                throw new InvalidOperationException($"Category with ID {id} not found");

            category.IsActive = false;
            _menuRepository.UpdateCategory(category);
        }

        public void DeleteCategory(string id)
        {
            if (!_menuRepository.CategoryExists(id))
                throw new InvalidOperationException($"Category with ID {id} not found");

            // Check if there are any menu items in this category
            var items = _menuRepository.GetItemsByCategory(id);
            if (items.Any())
                throw new InvalidOperationException($"Cannot delete category with ID {id} because it contains menu items");

            _menuRepository.DeleteCategory(id);
        }

        #endregion
    }
}