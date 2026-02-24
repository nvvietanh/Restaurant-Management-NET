using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog.Modifiers
{
    /// <summary>
    /// Lớp đại diện cho một tùy chọn modifier có thể áp dụng cho Item với phương thức tính giá theo giá ghi đè.
    /// </summary>
    public class ItemModifierOptionOverride : ItemModifierOption
    {
        public decimal NewPrice { get; set; } // e.g. 5.00
        
        public override decimal ApplyPrice(decimal basePrice)
        {
            return NewPrice;
        }
    }
}
