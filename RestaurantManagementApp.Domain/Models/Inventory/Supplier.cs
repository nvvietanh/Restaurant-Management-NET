namespace RestaurantManagementApp.Domain.Models.Inventory
{
    // Thông tin nhà cung cấp (vendor)
    public class Supplier : BaseModel
    {
        // Mã nhà cung cấp
        public string SupplierCode { get; set; } = null!;

        // Tên nhà cung cấp
        public string SupplierName { get; set; } = null!;

        // Thông tin liên hệ (email, phone, địa chỉ)
        public string? ContactInfo { get; set; }
    }
}
