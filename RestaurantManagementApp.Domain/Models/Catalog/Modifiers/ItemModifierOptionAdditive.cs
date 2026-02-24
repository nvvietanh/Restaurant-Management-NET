using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog.Modifiers
{
    /// <summary>
    /// Lớp đại diện cho một tùy chọn modifier có thể áp dụng cho Item với phương thức tính giá theo phép cộng/trừ.
    /// </summary>
    public class ItemModifierOptionAdditive : ItemModifierOption
    {
        public decimal PriceDelta { get; set; } // e.g. +1.00, -0.50

        public override decimal ApplyPrice(decimal basePrice)
        {
            return basePrice + PriceDelta;
        }
    }
}
