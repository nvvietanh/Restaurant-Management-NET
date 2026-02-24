using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Catalog
{
    /// <summary>
    /// Lớp đại diện cho một món ăn hoặc sản phẩm trong thực đơn của nhà hàng.
    /// </summary>
    public class Item : BaseModel
    {
        public string ItemCode { get; set; } = null!;
        public string ItemName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public bool IsActive { get; set; }

        // Các mức giá bán liên quan đến Item
        public ICollection<ItemPrice> Prices { get; set; } = new List<ItemPrice>();

        // quan hệ N-N với Category
        public ICollection<ItemCategory> Categories { get; set; } = new List<ItemCategory>();
    }
}
