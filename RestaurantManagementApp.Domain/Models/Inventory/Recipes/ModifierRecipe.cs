using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.JavaScript;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Inventory.Recipes
{
    /// <summary>
    /// Lớp đại diện cho công thức điều chỉnh (modifier recipe).
    /// </summary>
    public class ModifierRecipe : BaseModel
    {
        // Tên của Modifier Recipe (ví dụ: "Extra Toppings", "Sauces")
        public string ModifierRecipeName { get; set; } = null!;
        public string? Description { get; set; }

        // Danh sách các thành phần (ingredients) trong Modifier Recipe
        public Guid? RecipeId { get; set; }
        
        // Điều chỉnh áp dụng công thức này
        public Guid ItemModifierId { get; set; }

        public bool IsActive { get; set; }
    }
}
