using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    /// <summary>
    /// Lớp đại diện cho bàn trong nhà hàng
    /// </summary>
    public class Table : BaseModel
    {
        public string TableName { get; set; } = null!;
        public int RealCapacity { get; set; }
        public bool IsActive { get; set; }
    }
}
