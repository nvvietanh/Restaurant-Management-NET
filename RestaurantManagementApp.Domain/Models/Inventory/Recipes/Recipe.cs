using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Inventory.Recipes
{
    /// <summary>
    /// Lớp đại diện cho công thức (recipe) bao gồm danh sách các nguyên liệu.
    /// </summary>
    public class Recipe : BaseModel
    {
        public string RecipeCode { get; set; } = null!;
        public string RecipeName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public ICollection<RecipeIngredient> Ingredients { get; set; } = new List<RecipeIngredient>();
    }
}
