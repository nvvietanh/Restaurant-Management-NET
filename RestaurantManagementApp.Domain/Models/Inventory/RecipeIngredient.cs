namespace RestaurantManagementApp.Domain.Models.Inventory
{
    /// <summary>
    /// Liên kết mặt hàng kho vào công thức/menu (Recipe) để khi bán có thể trừ kho tự động.
    /// QuantityInBase lưu số lượng cần dùng, quy về đơn vị cơ sở của mặt hàng.
    /// </summary>
    public class RecipeIngredient : BaseModel
    {
        // FK tới mặt hàng được sử dụng
        public Guid InventoryItemId { get; set; }
        public InventoryItem InventoryItem { get; set; } = null!;

        public Guid? RecipeId { get; set; }

        // Số lượng dùng cho 1 đơn vị công thức, quy về đơn vị cơ sở
        public decimal QuantityInBase { get; set; }
    }
}

// TODO services:
// - RecipeService/RecipeIntegration: đồng bộ công thức và khả năng tính nguyên liệu cần cho đơn.
// - AutoConsumptionService: khi tạo đơn hàng tự động trừ kho theo RecipeIngredient và Rule.
