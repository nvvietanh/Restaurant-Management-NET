using System;
using System.Collections.Generic;

namespace RestaurantManagementApp.Application.DTOs.Orders
{
    public class ReservationHoldDto
    {
        public Guid Id { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public DateTime HoldStartTime { get; set; }
        public DateTime HoldExpiresAt { get; set; }
        public Guid TableId { get; set; }
        public Guid? ReservationId { get; set; }
        public string? Status { get; set; }
    }

    public class CreateReservationHoldDto
    {
        public string? SessionId { get; set; } = string.Empty;
        public DateTime HoldStartTime { get; set; }
        public Guid TableId { get; set; }
    }

    public class ReservationHoldResultDto
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public ReservationHoldDto? Hold { get; set; }
    }

    public class ConfirmReservationDto
    {
        public Guid HoldId { get; set; }
        // Optional payment/confirmation details
        public string? Notes { get; set; }
    }

    public class ReservationDto
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhoneNumber { get; set; } = string.Empty;
        public DateTime? CheckInAt { get; set; }
        public DateTime? CheckOutAt { get; set; }
        public string? Status { get; set; }
        public DateTime? ConfirmationDeadline { get; set; }
        public List<Guid> TableIds { get; set; } = new();
    }

    public class AvailabilityQueryDto
    {
        public DateTime Date { get; set; }
        public DateTime TimeSlot { get; set; }
        // Optional: number of seats needed etc.
        public int? PartySize { get; set; }
    }
}
