namespace RestaurantManagementApp.Application.DTOs.Catalog
{
    public class ItemDto
    {
        public Guid Id { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public List<Guid> CategoryIds { get; set; } = new();
        public List<string> CategoryNames { get; set; } = new(); // For display
        public decimal? CurrentPrice { get; set; } // Active price with latest EffectiveFrom
        public DateTime? CurrentPriceEffectiveFrom { get; set; }
        public string? Currency { get; set; }
    }

    public class CreateItemDto
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public List<Guid> CategoryIds { get; set; } = new();
    }

    public class UpdateItemDto
    {
        public Guid Id { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public List<Guid> CategoryIds { get; set; } = new();
    }

    public class ItemPriceDto
    {
        public Guid Id { get; set; }
        public Guid ItemId { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string? PriceType { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class CreateItemPriceDto
    {
        public Guid ItemId { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string? PriceType { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateItemPriceDto
    {
        public Guid Id { get; set; }
        public decimal Price { get; set; }
        public string Currency { get; set; } = "VND";
        public string? PriceType { get; set; }
        public DateTime? EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateItemCategoriesDto
    {
        public Guid Id { get; set; }
        public List<Guid> CategoryIds { get; set; } = new();
    }
}
