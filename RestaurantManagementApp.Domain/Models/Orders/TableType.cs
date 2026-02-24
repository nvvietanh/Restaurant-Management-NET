using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    public class TableType : BaseModel
    {
        public string TableTypeCode { get; set; } = string.Empty;
        public string TableTypeName { get; set; } = string.Empty;
        public int DefaultCapacity { get; set; }
        public string Description { get; set; } = string.Empty;
    }
}
