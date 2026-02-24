using System;

namespace RestaurantManagementApp.Domain.Models.Catalog
{
    /// <summary>
    /// Giá bán cho một Item. Hỗ trợ nhiều loại giá (ví dụ: Normal, HappyHour, Takeaway, BlackFriday,...),
    /// tiền tệ và khoảng hiệu lực để có thể quản lý lịch sử giá.
    /// </summary>
    public class ItemPrice : BaseModel
    {
        // FK tới Item
        public Guid ItemId { get; set; }
        public Item Item { get; set; } = null!;

        // Giá bán theo đơn vị tiền tệ (ví dụ: 100.50)
        public decimal Price { get; set; }

        // Mã tiền tệ (ví dụ: VND, USD)
        public string Currency { get; set; } = "VND";

        // Kiểu giá (ví dụ: "Normal", "HappyHour", "Takeaway", "Online")
        public string? PriceType { get; set; }

        // Giá có hiệu lực từ... đến...
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        // Active flag để quản lý thay đổi giá mà không xóa
        // Nếu cùng 1 item có nhiều giá active, thì lấy giá mới nhất theo EffectiveFrom
        public bool IsActive { get; set; } = true;
    }
}
/*
TODO:
- PricingService: tìm giá áp dụng cho một Item (theo loại giá, location, thời điểm), quản lý lịch sử giá.
- PriceOverrideService: cho phép ghi đè giá theo order/kênh bán và lưu audit.
*/
