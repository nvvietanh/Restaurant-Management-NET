using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagementApp.Domain.Models.Orders
{
    public class ReservationHold : BaseModel
    {
        // Session identifier for the client flow (e.g., filling-form session)
        public string SessionId { get; set; } = null!;

        // The timeslot start this hold targets. This property is used as the
        // canonical timeslot (no separate TimeSlotStart/End). Application layer
        // is responsible for presenting selectable minute-granularity values
        // (e.g. 16:00, 16:15, 16:30).
        public DateTime HoldStartTime { get; set; }

        // When the hold expires and should be considered released (TTL).
        public DateTime HoldExpiresAt { get; set; }

        // Optional link to the Reservation if the hold was confirmed/promoted.
        public Guid? ReservationId { get; set; }

        // Status of the hold lifecycle (FillingForm, Held, Confirmed, Expired)
        public ReservationHoldStatus Status { get; set; }

        // FK to table
        public Guid TableId { get; set; }

        // nav prop to Table
        public Table? Table { get; set; }
    }
    public enum ReservationHoldStatus
    {
        FillingForm = 0,    // bắt đầu tạo hold, điền form thông tin
        Held = 1,           // hold đã được tạo thành công // có thể ko dùng đến trạng thái này // thay vào đó FillingForm -> Confirmed luôn
        Confirmed = 2,      // hold đã được xác nhận thành đặt chỗ (đã tạo bản ghi Reservation có chứa ConfirmationDeadline)
        Expired = 3,        // hold đã hết hạn (không còn giữ chỗ nữa)
        Cancelled = 4       // hold đã bị hủy bởi khách hàng hoặc hệ thống
    }
}


/*



*/
