using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Catalog.Modifiers
{
    /// <summary>
    /// Lớp đại diện cho một nhóm modifier có thể áp dụng cho Item
    /// </summary>
    public class ItemModifierGroup : BaseModel
    {
        public string ItemModifierGroupCode { get; set; } = null!;
        public string ItemModifierGroupName { get; set; } = null!;
        public bool IsRequired { get; set; }
        public int MinSelection { get; set; }
        public int MaxSelection { get; set; }
        public bool IsExclusive { get; set; } // If true, only one modifier can be selected
        public SortOrder SortOrder { get; set; }
        public bool IsActive { get; set; }
        // Navigation property to related ItemModifiers
        public List<ItemModifierOption> ItemModifiers { get; set; } = new List<ItemModifierOption>();
    }
}

/*
Ví dụ: Một nhóm modifier "Toppings" có thể bao gồm các modifier như "Phô mai", "Nấm", "Ớt chuông", v.v.
Khi khách hàng đặt món pizza, họ có thể chọn từ nhóm modifier này để tùy chỉnh món ăn của mình. 
*/
