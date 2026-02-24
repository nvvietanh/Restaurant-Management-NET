namespace RestaurantManagementApp.Domain.Models.Orders
{
    // Dòng chi tiết trên hóa đơn: tham chiếu tới OrderItem (flexible)
    /// <summary>
    /// Lớp đại diện cho một dòng chi tiết trong hóa đơn.
    /// Quan hệ giữa Bill và OrderItem là N-N thông qua BillLine
    /// </summary>
    public class BillLine : BaseModel
    {
        // FK tới Bill
        public Guid BillId { get; set; }
        public Bill Bill { get; set; } = null!;

        // FK tới OrderItem
        public Guid? OrderItemId { get; set; }
        public OrderItem? OrderItem { get; set; }

        // snapshot data
        public decimal? Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public decimal? LineTotal { get; set; }
    }
}
