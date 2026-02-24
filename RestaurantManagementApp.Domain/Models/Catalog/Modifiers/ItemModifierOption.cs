using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog.Modifiers
{
    /// <summary>
    /// Lớp cơ sở cho một tùy chọn modifier có thể áp dụng cho Item
    /// </summary>
    public abstract class ItemModifierOption : BaseModel
    {
        public string ItemModifierOptionCode { get; set; } = null!;
        public string ItemModifierOptionName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public Guid ModifierGroupId { get; set; } // FK to Modifier Group

        // PriceDelta
        public abstract decimal ApplyPrice(decimal basePrice);
    }
}
