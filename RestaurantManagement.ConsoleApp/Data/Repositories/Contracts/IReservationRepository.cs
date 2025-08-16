using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface cho Reservation
    /// </summary>
    internal interface IReservationRepository
    {
        IEnumerable<Reservation> GetAll();
        Reservation GetById(string id);
        IEnumerable<Reservation> GetByCustomerId(string customerId);
        IEnumerable<Reservation> GetByTableId(string tableId);
        IEnumerable<Reservation> GetByDate(DateTime date);
        IEnumerable<Reservation> GetByStatus(string status);
        void Add(Reservation reservation);
        void Update(Reservation reservation);
        void Delete(string id);
        bool Exists(string id);
    }
}