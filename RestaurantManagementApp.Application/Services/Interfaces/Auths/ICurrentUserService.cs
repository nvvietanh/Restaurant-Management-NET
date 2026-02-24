namespace RestaurantManagementApp.Application.Services.Interfaces.Auths
{
    /// <summary>
    /// Quản lý thông tin người dùng hiện tại
    /// </summary>
    public interface ICurrentUserService
    {
        /// <summary>
        /// Lấy ID của người dùng hiện tại
        /// </summary>
        int? UserId { get; }
        
        /// <summary>
        /// Lấy tên đăng nhập của người dùng hiện tại
        /// </summary>
        string? Username { get; }
        
        /// <summary>
        /// Lấy ID của nhân viên hiện tại nếu họ là nhân viên
        /// </summary>
        int? EmployeeId { get; }
        
        /// <summary>
        /// Lấy địa chỉ IP của người dùng hiện tại
        /// </summary>
        string? IpAddress { get; }
        
        /// <summary>
        /// Kiểm tra xem người dùng đã xác thực hay chưa
        /// </summary>
        bool IsAuthenticated { get; }
    }
}