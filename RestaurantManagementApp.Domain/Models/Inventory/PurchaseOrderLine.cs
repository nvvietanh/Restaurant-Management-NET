namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho một dòng chi tiết trong đơn đặt hàng Purchase Order.
    /// </summary>
    public class PurchaseOrderLine : BaseModel
    {
        public Guid PurchaseOrderId { get; set; }
        public PurchaseOrder PurchaseOrder { get; set; } = null!;

        // FK tới mặt hàng
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;

        // Số lượng đặt, quy về đơn vị cơ sở
        public decimal OrderedQuantityInBase { get; set; }

        // Số lượng thực tế đã nhận, quy về đơn vị cơ sở (nullable nếu chưa nhận)
        public decimal? ReceivedQuantityInBase { get; set; }

        // Đơn vị dùng khi đặt (ví dụ: box)
        public Guid? ItemUnitId { get; set; }
        public InventoryItemUnit? ItemUnit { get; set; }

        // Giá trên mỗi đơn vị đặt (ví dụ: price per box)
        public decimal? UnitPrice { get; set; }
    }
}
/*
Services cần cài đặt:
- POReceivingHandler: validate received qty, create InventoryTransaction receipts, update PO line received qty.
- CostingService: cập nhật giá vốn theo lô/hàng nhập (FIFO, weighted-average).
- InvoiceMatchingService: đối soát PO/GRN với hóa đơn nhà cung cấp (2-way/3-way match).
*/
