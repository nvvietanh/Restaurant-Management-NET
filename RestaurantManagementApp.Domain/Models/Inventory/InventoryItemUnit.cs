namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho một đơn vị cụ thể của một mặt hàng (ví dụ: Box, Piece).
    /// Chứa hệ số quy đổi về đơn vị cơ sở và chi phí tính theo đơn vị này khi nhập hàng.
    /// </summary>
    public class InventoryItemUnit : BaseModel
    {
        // Tên đơn vị (ví dụ: "Box", "Piece")
        public string InventoryItemUnitName { get; set; } = null!;

        // Hệ số quy đổi về đơn vị cơ sở (ví dụ: 1 box = 12 pieces -> Factor = 12)
        public decimal ConversionFactorToBase { get; set; }

        // Giá trên mỗi đơn vị này (có thể dùng khi nhận hàng theo box, kg...)
        public decimal? CostPerUnit { get; set; }

        // FK tới InventoryItem
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;
    }
}

/*
Services cần cài đặt:
- PricingService: duy trì cost per unit, hỗ trợ cập nhật giá nhập theo lot/lead.
- ReceivingService: khi nhận hàng theo đơn vị này, chuyển đổi qty -> base và tạo InventoryTransaction Receipt.
TODO:
- PricingService: quản lý giá theo đơn vị, quy đổi khi bán.
- ReceivingService: xử lý nhập kho, mapping từ UoM của PO vào đơn vị của mặt hàng.
*/
