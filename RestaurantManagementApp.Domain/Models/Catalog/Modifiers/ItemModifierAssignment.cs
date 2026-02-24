using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog.Modifiers
{
    /// <summary>
    /// Lớp đại diện cho việc gán một nhóm modifier cho một Item (món).
    /// </summary>
    public class ItemModifierAssignment : BaseModel
    {
        // gán modifier group cho item
        public Guid MenuItemId { get; set; }
        public Guid ModifierGroupId { get; set; }
        public Item MenuItem { get; set; } = null!;
        public ItemModifierGroup ModifierGroup { get; set; } = null!;
    }
}
