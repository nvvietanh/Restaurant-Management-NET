using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents a menu category.
    /// </summary>
    public class MenuCategory
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int DisplayOrder { get; set; } // Order in which the category is displayed in the menu
        public bool IsActive { get; set; }

        public MenuCategory()
        {
            Id = System.Guid.NewGuid().ToString();
            IsActive = true;
        }

        public MenuCategory(string name, string description, int displayOrder)
        {
            Id = System.Guid.NewGuid().ToString();
            Name = name;
            Description = description;
            DisplayOrder = displayOrder;
            IsActive = true;
        }
    }
}