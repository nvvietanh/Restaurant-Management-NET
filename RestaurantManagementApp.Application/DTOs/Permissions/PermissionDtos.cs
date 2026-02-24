using System.ComponentModel.DataAnnotations;

namespace RestaurantManagementApp.Application.DTOs.Permissions
{
    public class PermissionDto
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Module { get; set; }
        public string? Action { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ModifiedDate { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
    }

    public class CreatePermissionDto
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string? Name { get; set; }
        
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        
        [Required(ErrorMessage = "Module is required")]
        [StringLength(50, ErrorMessage = "Module cannot exceed 50 characters")]
        public string? Module { get; set; }
        
        [Required(ErrorMessage = "Action is required")]
        [StringLength(50, ErrorMessage = "Action cannot exceed 50 characters")]
        public string? Action { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdatePermissionDto
    {
        public Guid Id { get; set; }
        
        [Required(ErrorMessage = "Name is required")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string? Name { get; set; }
        
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters")]
        public string? Description { get; set; }
        
        [Required(ErrorMessage = "Module is required")]
        [StringLength(50, ErrorMessage = "Module cannot exceed 50 characters")]
        public string? Module { get; set; }
        
        [Required(ErrorMessage = "Action is required")]
        [StringLength(50, ErrorMessage = "Action cannot exceed 50 characters")]
        public string? Action { get; set; }
        public bool IsActive { get; set; }
    }

    public class RolePermissionDto
    {
        public Guid RoleId { get; set; }
        public Guid PermissionId { get; set; }
        public string? RoleName { get; set; }
        public string? PermissionName { get; set; }
        public string? PermissionDescription { get; set; }
        public string? Module { get; set; }
        public string? Action { get; set; }
        public DateTime AssignedDate { get; set; }
    }

    public class AssignPermissionDto
    {
        public Guid RoleId { get; set; }
        public List<Guid> PermissionIds { get; set; } = new List<Guid>();
    }
}