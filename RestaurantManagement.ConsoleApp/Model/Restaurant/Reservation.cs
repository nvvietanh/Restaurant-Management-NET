using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Model.Restaurant
{
    /// <summary>
    /// Represents a reservation.
    /// </summary>
    public class Reservation
    {
        public string Id { get; set; }
        public string CustomerId { get; set; }
        public string TableId { get; set; }
        public DateTime ReservationTime { get; set; }
        public int GuestCount { get; set; }
        public string Status { get; set; }  // "Pending", "Confirmed", "CheckedIn", "Completed", "Cancelled"
        public DateTime? CheckInTime { get; set; }
        public DateTime? CheckOutTime { get; set; }
        public string SpecialRequests { get; set; } = string.Empty;

        public Reservation()
        {
            Id = Guid.NewGuid().ToString();
            Status = "Pending";
        }

        public Reservation(string customerId, string tableId, DateTime reservationTime, int guestCount)
        {
            Id = Guid.NewGuid().ToString();
            CustomerId = customerId;
            TableId = tableId;
            ReservationTime = reservationTime;
            GuestCount = guestCount;
            Status = "Pending";
        }

        public void Confirm()
        {
            Status = "Confirmed";
        }

        public void CheckIn()
        {
            CheckInTime = DateTime.Now;
            Status = "CheckedIn";
        }

        public void Complete()
        {
            CheckOutTime = DateTime.Now;
            Status = "Completed";
        }

        public void Cancel()
        {
            Status = "Cancelled";
        }
    }
}