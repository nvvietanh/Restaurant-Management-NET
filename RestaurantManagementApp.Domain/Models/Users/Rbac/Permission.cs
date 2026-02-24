namespace RestaurantManagementApp.Domain.Models.Users.Rbac
{
    /// <summary>
    /// Một quyền cụ thể trong hệ thống, xác định các hành động có thể thực hiện trên các tài nguyên khác nhau.
    /// </summary>
    public class Permission : BaseModel
    {
        public string Resource { get; set; } = null!; // e.g., "Order", "Menu"
        public string Action { get; set; } = null!;   // e.g., "Create", "Read", "Update", "Delete"
        public string? Description { get; set; }

        public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}

/*
-- Thêm quyền CRUD operations cho từng Resource
INSERT INTO RBAC.Permissions (Resource, Action, Description) VALUES

-- Order Management
('Order', 'Create', 'Tạo đơn hàng mới'),
('Order', 'Read', 'Xem danh sách và chi tiết đơn hàng'),
('Order', 'Update', 'Cập nhật đơn hàng'),
('Order', 'Delete', 'Xóa đơn hàng'),
('Order', 'Cancel', 'Hủy đơn hàng'),
('Order', 'Confirm', 'Xác nhận đơn hàng'),

-- Menu Management
('Menu', 'Create', 'Thêm món ăn vào menu'),
('Menu', 'Read', 'Xem menu'),
('Menu', 'Update', 'Cập nhật menu'),
('Menu', 'Delete', 'Xóa món khỏi menu'),
('Menu', 'Publish', 'Công bố menu'),

-- Bill Management
('Bill', 'Create', 'Tạo hóa đơn'),
('Bill', 'Read', 'Xem hóa đơn'),
('Bill', 'Update', 'Cập nhật hóa đơn'),
('Bill', 'Print', 'In hóa đơn'),
('Bill', 'Refund', 'Hoàn tiền'),

-- Table Management
('Table', 'Create', 'Thêm bàn mới'),
('Table', 'Read', 'Xem danh sách bàn'),
('Table', 'Update', 'Cập nhật thông tin bàn'),
('Table', 'Reserve', 'Đặt bàn'),
('Table', 'Release', 'Trả bàn'),

-- Inventory Management
('Inventory', 'Create', 'Thêm nguyên liệu'),
('Inventory', 'Read', 'Xem kho'),
('Inventory', 'Update', 'Cập nhật kho'),
('Inventory', 'Import', 'Nhập kho'),
('Inventory', 'Export', 'Xuất kho'),

-- User Management (Admin functions)
('User', 'Create', 'Tạo tài khoản người dùng'),
('User', 'Read', 'Xem danh sách người dùng'),
('User', 'Update', 'Cập nhật người dùng'),
('User', 'Delete', 'Xóa người dùng'),
('User', 'AssignRole', 'Gán quyền cho người dùng'),

-- Report Management
('Report', 'Sales', 'Xem báo cáo doanh thu'),
('Report', 'Inventory', 'Xem báo cáo kho'),
('Report', 'Export', 'Xuất báo cáo');
*/
