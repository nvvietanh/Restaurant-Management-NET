using System;
using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho đơn đặt hàng từ nhà cung cấp.
    /// Chứa các dòng PO, mỗi dòng mô tả mặt hàng, đơn vị đặt, số lượng và giá
    /// </summary>
    public class PurchaseOrder : BaseModel
    {
        // Số PO (dùng để tra cứu)
        public string? PoNumber { get; set; }

        // Nhà cung cấp cung cấp PO này
        public Guid SupplierId { get; set; }
        public Supplier Supplier { get; set; } = null!;

        // Các dòng trong PO
        public ICollection<PurchaseOrderLine> Lines { get; set; } = new List<PurchaseOrderLine>();
    }
}
/*
TODO:
- PurchaseOrderService: tạo PO, cập nhật trạng thái PO (Pending, PartiallyReceived, Closed), đóng PO khi nhận xong.
- ReceivingService: khi nhận hàng, cập nhật PurchaseOrderLine.ReceivedQuantityInBase, tạo InventoryTransaction (Receipt), xử lý partial receipts và returns.
- APIntegration: tích hợp với AccountsPayable để đối soát hóa đơn nhà cung cấp.
*/
