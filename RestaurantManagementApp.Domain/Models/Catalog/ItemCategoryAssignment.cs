using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog
{
    public class ItemCategoryAssignment : BaseModel
    {
        // FK to Item
        public Guid ItemId { get; set; }
        public Item? Item { get; set; }

        // FK to ItemCategory
        public Guid ItemCategoryId { get; set; }
        public ItemCategory? ItemCategory { get; set; }
    }
}
