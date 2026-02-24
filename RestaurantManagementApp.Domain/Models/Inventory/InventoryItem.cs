using System.Collections.Generic;

namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Lớp đại diện cho mặt hàng trong kho.
    /// </summary>
    public class InventoryItem : BaseModel
    {
        public string IventoryItemCode { get; set; } = null!;
        // Tên mặt hàng (ví dụ: "Tomato", "Chicken Breast")
        public string InventoryItemName { get; set; } = null!;

        // Mã hàng (Stock Keeping Unit)
        public string? Sku { get; set; } // mã hàng (Stock Keeping Unit)

        // Mô tả chi tiết về mặt hàng
        public string? Description { get; set; }

        // Đơn vị lưu kho cơ sở (Base Unit). Tất cả các phép tính số lượng sẽ quy về đơn vị này.
        public Guid BaseUnitId { get; set; }
        public UnitOfMeasure BaseUnit { get; set; } = null!;

        // Các đơn vị bổ sung cho cùng một mặt hàng (ví dụ: 1 box = 12 pieces)
        public ICollection<InventoryItemUnit> ItemUnits { get; set; } = new List<InventoryItemUnit>();

        // Liên kết tới nơi sử dụng mặt hàng trong công thức/recipe (dùng để tạo transaction khi bán)
        public ICollection<RecipeIngredient> RecipeUsages { get; set; } = new List<RecipeIngredient>();
    }
}
/*
TODO services:
- truy vấn tồn kho, chuyển đổi đơn vị, điều chỉnh tồn, tính tồn theo nhiều location.
- tạo yêu cầu mua, ánh xạ từ item -> supplier catalog.
- khi bán 1 món, trả về các RecipeIngredient để sinh InventoryTransaction xuất kho.
- cảnh báo tồn thấp và tạo requisitions/PO tự động.
- tính giá vốn trung bình/FIFO theo batch/lot.
*/
