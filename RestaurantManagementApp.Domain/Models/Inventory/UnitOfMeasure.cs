namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Đơn vị đo chuẩn (Unit of Measure)
    /// Ví dụ: Kilogram, Piece, Litre. Dùng làm đơn vị cơ sở hoặc định nghĩa các đơn vị chung.
    /// Services cần cài đặt:
    /// - UnitService / UnitConversionService: quản lý đơn vị, chuyển đổi giữa đơn vị, tìm hệ số quy đổi.
    /// - ReferenceDataService: CRUD cho danh sách đơn vị (UI/seed/administration).
    /// </summary>
    public class UnitOfMeasure : BaseModel
    {
        // Tên đầy đủ của đơn vị (ví dụ: "Kilogram", "Piece")
        public string UnitOfMeasureName { get; set; } = null!;

        // Viết tắt (ví dụ: "kg", "pc")
        public string? Abbreviation { get; set; }
    }
}
