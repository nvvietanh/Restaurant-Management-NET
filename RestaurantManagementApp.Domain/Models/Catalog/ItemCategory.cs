using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog
{
    /// <summary>
    /// Lớp đại diện cho danh mục món
    /// </summary>
    public class ItemCategory : BaseModel
    {
        public string ItemCategoryCode { get; set; } = null!;
        public string ItemCategoryName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsActive { get; set; }

        // quan hệ đệ quy cho sub-categories
        public Guid? ParentCategoryId { get; set; }
        public ItemCategory? ParentCategory { get; set; }

        // Many-to-many: items in this category
        public ICollection<Item> Items { get; set; } = new List<Item>();
    }
}
