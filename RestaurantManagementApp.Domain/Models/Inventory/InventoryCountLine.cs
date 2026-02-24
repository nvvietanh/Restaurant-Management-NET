namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho một dòng chi tiết trong phiếu kiểm kê kho.
    /// </summary>
    public class InventoryCountLine : BaseModel
    {
        public Guid InventoryCountId { get; set; }
        public InventoryCount InventoryCount { get; set; } = null!;

        // FK tới mặt hàng được kiểm kê
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;

        // Số lượng đếm được, quy về đơn vị cơ sở
        public decimal CountedQuantityInBase { get; set; }
    }
}
