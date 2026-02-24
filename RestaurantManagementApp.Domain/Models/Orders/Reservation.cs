using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    /// <summary>
    /// Lớp đại diện cho đặt chỗ (reservation)
    /// Đặt chỗ rồi mới gọi món (order)
    /// </summary>
    public class Reservation : BaseModel
    {
        // loại đặt chỗ: Dine-in (ăn tại chỗ) hoặc Takeaway (mang về)
        public string CustomerName { get; set; } = null!;
        public string CustomerPhoneNumber { get; set; } = null!;
        public string? CustomerEmail { get; set; } = null!;

        // check-in and check-out time (for dine-in)
        public DateTime? CheckInAt { get; set; }
        public DateTime? CheckOutAt { get; set; }
        public ReservationStatus Status { get; set; }

        // Thời hạn xác nhận đặt chỗ (15 phút tính từ lúc ReservationHold.HoldStartTime)
        // for (dine-in) reservations to avoid no-shows
        // cũng có thể dùng trong trường hợp đặt cọc trước rất lâu để giữ chỗ
        public DateTime? ConfirmationDeadline { get; set; }

        // navigation property // may has many TableReservations
        public List<TableReservation> TableReservations { get; set; } = new List<TableReservation>();

        // navigation property: a Reservation may have many Orders (1 - N)
        public List<Order> Orders { get; set; } = new List<Order>();

        // reservation time represented by CreatedAt from BaseModel
    }

    public enum ReservationStatus
    {
        // Giai đoạn 15 phút: Đã tạo đơn, đang chờ user chuyển khoản hoặc bấm xác nhận cuối
        PendingPayment = 0,

        // Đã thành công (Giữ bàn cho đến giờ ăn)
        Confirmed = 1,

        // Quá hạn 15 phút mà không xử lý -> Hủy
        Expired = 2,

        Cancelled = 3,
        Completed = 4
    }
}
