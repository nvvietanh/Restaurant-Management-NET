using System;

namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho một bản ghi điều chỉnh tồn kho.
    /// </summary>
    public class StockAdjustment : BaseModel
    {
        // FK tới mặt hàng được điều chỉnh
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;

        // Số lượng điều chỉnh (quy về đơn vị cơ sở). Dương nếu tăng, âm nếu giảm.
        public decimal QuantityInBase { get; set; }

        // Lý do điều chỉnh
        public string? Reason { get; set; }

        // Thời điểm điều chỉnh
        public DateTime AdjustedAt { get; set; } = DateTime.UtcNow;
    }
}

// TODO:
// - StockAdjustmentService: xử lý điều chỉnh tồn kho, audit trail, rollback khi cần.
// - InventoryAuditService: tổng hợp lịch sử điều chỉnh cho báo cáo.
