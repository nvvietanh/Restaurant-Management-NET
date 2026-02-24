using System;

namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho một giao dịch kho.
    /// Ghi nhận mọi luồng vào/ra/di chuyển/điều chỉnh, dùng để tính tồn kho và chi phí
    /// </summary>
    public class InventoryTransaction : BaseModel
    {
        // Loại giao dịch
        public InventoryTransactionType TransactionType { get; set; }

        // FK tới mặt hàng
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;

        // Số lượng quy về đơn vị cơ sở (Base Unit)
        public decimal QuantityInBase { get; set; }

        // Thông tin đơn vị dùng tại thời điểm giao dịch (giá có thể tính theo đơn vị này)
        public Guid? ItemUnitId { get; set; }
        public InventoryItemUnit? ItemUnit { get; set; }

        // Tổng chi phí cho giao dịch (nếu có), ví dụ khi nhập hàng
        public decimal? TotalCost { get; set; }

        // Tham chiếu đến nguồn gốc (ví dụ: PurchaseOrderLine) để truy vết (hiện chưa được chuẩn hóa)
        public Guid? ReferenceId { get; set; }
        public string? ReferenceType { get; set; }
    }

    /// <summary>
    /// Enum định nghĩa các loại giao dịch kho.
    /// </summary>
    public enum InventoryTransactionType
    {
        Receipt,    // Nhập kho từ nhà cung cấp
        Issue,      // Sử dụng trong sản xuất hoặc bán hàng (xuất kho)
        Transfer,   // Chuyển kho giữa các vị trí
        Adjustment   // Điều chỉnh tồn kho (khi kiểm kê hoặc chỉnh sửa thủ công)
    }
}
/*
Services cần cài đặt:
- InventoryTransactionService: tạo transaction (Receipt/Issue/Transfer/Adjustment), đảm bảo atomicity và cập nhật stock cache.
- CostingService: tính chi phí nhập kho (FIFO/LIFO/AVCO) dựa trên InventoryTransaction receipts để sinh COGS.
*/
