using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Inventory.Recipes
{
    /// <summary>
    /// Lớp đại diện cho công thức món ăn hoặc sản phẩm.
    /// </summary>
    public class ItemRecipe : BaseModel
    {
        public string ItemRecipeName { get; set; } = null!;
        public string? Description { get; set; }

        // Món ăn hoặc sản phẩm mà công thức này tạo ra
        public Guid ItemId { get; set; }
        public Catalog.Item Item { get; set; } = null!;

        // Danh sách nguyên liệu trong công thức
        public Guid RecipeId { get; set; }
        public Recipe Recipe { get; set; } = null!;

        // Thời gian chuẩn bị (phút)
        public int PreparationTimeMinutes { get; set; }
        // Thời gian nấu (phút)
        public int CookingTimeMinutes { get; set; }
        // Tổng thời gian (phút)
        public int TotalTimeMinutes => PreparationTimeMinutes + CookingTimeMinutes;

        // Hướng dẫn chế biến
        public string? Instructions { get; set; }
        public string? Notes { get; set; }
    }
}
