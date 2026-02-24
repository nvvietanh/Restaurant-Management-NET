namespace RestaurantManagementApp.Application.DTOs.Catalog
{
    public class ItemCategoryDto
    {
        public Guid Id { get; set; }
        public string ItemCategoryCode { get; set; } = string.Empty;
        public string ItemCategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public Guid? ParentCategoryId { get; set; }
        public string? ParentCategoryName { get; set; }
    }

    public class CreateItemCategoryDto
    {
        public string ItemCategoryCode { get; set; } = string.Empty;
        public string ItemCategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? ParentCategoryId { get; set; }
    }

    public class UpdateItemCategoryDto
    {
        public Guid Id { get; set; }
        public string ItemCategoryCode { get; set; } = string.Empty;
        public string ItemCategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsActive { get; set; } = true;
        public Guid? ParentCategoryId { get; set; }
    }
}
