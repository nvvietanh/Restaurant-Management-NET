using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository cho qu?n l� th?c ??n
    /// </summary>
    internal class MenuRepository : IMenuRepository
    {
        private readonly List<MenuItem> _items = new List<MenuItem>();
        private readonly List<MenuCategory> _categories = new List<MenuCategory>();

        public IEnumerable<MenuItem> GetAllItems()
        {
            return new List<MenuItem>(_items);
        }

        public MenuItem GetItemById(string id)
        {
            return _items.FirstOrDefault(i => i.Id == id);
        }

        public IEnumerable<MenuItem> GetItemsByCategory(string categoryId)
        {
            return _items.Where(i => i.CategoryId == categoryId).ToList();
        }

        public IEnumerable<MenuItem> GetActiveItems()
        {
            return _items.Where(i => i.IsActive).ToList();
        }

        public void AddItem(MenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _items.Add(item);
        }

        public void UpdateItem(MenuItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            int index = _items.FindIndex(i => i.Id == item.Id);
            if (index >= 0)
                _items[index] = item;
        }

        public void DeleteItem(string id)
        {
            var item = GetItemById(id);
            if (item != null)
                _items.Remove(item);
        }

        public bool ItemExists(string id)
        {
            return _items.Any(i => i.Id == id);
        }

        public IEnumerable<MenuCategory> GetAllCategories()
        {
            return new List<MenuCategory>(_categories);
        }

        public MenuCategory GetCategoryById(string id)
        {
            return _categories.FirstOrDefault(c => c.Id == id);
        }

        public IEnumerable<MenuCategory> GetActiveCategories()
        {
            return _categories.Where(c => c.IsActive).ToList();
        }

        public void AddCategory(MenuCategory category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            _categories.Add(category);
        }

        public void UpdateCategory(MenuCategory category)
        {
            if (category == null)
                throw new ArgumentNullException(nameof(category));

            int index = _categories.FindIndex(c => c.Id == category.Id);
            if (index >= 0)
                _categories[index] = category;
        }

        public void DeleteCategory(string id)
        {
            var category = GetCategoryById(id);
            if (category != null)
                _categories.Remove(category);
        }

        public bool CategoryExists(string id)
        {
            return _categories.Any(c => c.Id == id);
        }
    }
}