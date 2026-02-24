using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Users.Rbac
{
    /// <summary>
    /// Quy tắc phân tách nhiệm vụ (Segregation of Duties)
    /// Mỗi quy tắc xác định một cặp vai trò không thể được gán cùng một người dùng để tránh xung đột quyền
    /// </summary>
    public class SoDRule : BaseModel
    {
        // mutually exclusive role pairs
        public Guid RoleAId { get; set; }
        public Guid RoleBId { get; set; }
        
        // Navigation properties
        public Role? RoleA { get; set; }
        public Role? RoleB { get; set; }
        public string? Description { get; set; }
    }
}
