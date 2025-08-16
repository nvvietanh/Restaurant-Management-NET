using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents a menu item.
    /// </summary>
    public class MenuItem
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string CategoryId { get; set; }
        public string ImageUrl { get; set; }
        public int PreparationTimeMinutes { get; set; }
        public bool IsVegetarian { get; set; }
        public bool IsSpicy { get; set; }
        public bool IsActive { get; set; }
        public List<MenuItemOption> Options { get; set; } = new List<MenuItemOption>();

        public MenuItem()
        {
            Id = System.Guid.NewGuid().ToString();
            IsActive = true;
        }

        public MenuItem(string name, string description, decimal price, string categoryId)
        {
            Id = System.Guid.NewGuid().ToString();
            Name = name;
            Description = description;
            Price = price;
            CategoryId = categoryId;
            IsActive = true;
            PreparationTimeMinutes = 15; // Default preparation time is 15 minutes
        }
    }

    /// <summary>
    /// Represents an option for a menu item, such as size or additional toppings.
    /// </summary>
    public class MenuItemOption
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal AdditionalPrice { get; set; }
        public bool IsDefault { get; set; }

        public MenuItemOption()
        {
            Id = System.Guid.NewGuid().ToString();
        }
    }
}