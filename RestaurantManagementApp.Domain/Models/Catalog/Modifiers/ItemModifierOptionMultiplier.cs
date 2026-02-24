using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog.Modifiers
{
    /// <summary>
    /// Lớp đại diện cho một tùy chọn modifier có thể áp dụng cho Item với phương thức tính giá theo hệ số nhân.
    /// </summary>
    public class ItemModifierOptionMultiplier : ItemModifierOption
    {
        public decimal Multiplier { get; set; } // e.g. 1.5 for 50% increase

        public override decimal ApplyPrice(decimal basePrice)
        {
            return basePrice * Multiplier;
        }
    }
}
