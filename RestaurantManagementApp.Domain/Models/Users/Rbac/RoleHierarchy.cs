using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Users.Rbac
{
    /// <summary>
    /// Lớp đại diện cho thực thể liên kết quan hệ cha-con giữa các Role
    /// Role cha - senior role/parent role bao gồm tất cả các quyền của role con - junior role/child role
    /// Một role có thể có nhiều role cha và nhiều role con
    /// </summary>
    public class RoleHierarchy
    {
        public Guid ParentRoleId { get; set; }
        public Role ParentRole { get; set; } = null!;

        public Guid ChildRoleId { get; set; }
        public Role ChildRole { get; set; } = null!;
    }
}
