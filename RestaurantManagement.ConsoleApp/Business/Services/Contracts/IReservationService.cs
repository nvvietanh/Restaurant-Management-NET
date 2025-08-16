using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Service interface cho qu?n l� ??t b�n
    /// </summary>
    internal interface IReservationService
    {
        List<Reservation> GetAllReservations();
        Reservation GetReservationById(string id);
        List<Reservation> GetReservationsByCustomer(string customerId);
        List<Reservation> GetReservationsByTable(string tableId);
        List<Reservation> GetReservationsByDate(DateTime date);
        List<Table> GetAvailableTables(DateTime reservationTime, int partySize);
        bool IsTableAvailable(string tableId, DateTime reservationTime);
        Reservation CreateReservation(string customerId, string tableId, DateTime reservationTime, int guestCount);
        void UpdateReservation(Reservation reservation);
        void ConfirmReservation(string reservationId);
        void CheckInReservation(string reservationId);
        void CompleteReservation(string reservationId);
        void CancelReservation(string reservationId);
    }
}