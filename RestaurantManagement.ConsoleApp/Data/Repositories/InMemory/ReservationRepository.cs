using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository cho qu?n l� ??t b�n
    /// </summary>
    internal class ReservationRepository : IReservationRepository
    {
        private readonly List<Reservation> _reservations = new List<Reservation>();

        public IEnumerable<Reservation> GetAll()
        {
            return new List<Reservation>(_reservations);
        }

        public Reservation GetById(string id)
        {
            return _reservations.FirstOrDefault(r => r.Id == id);
        }

        public IEnumerable<Reservation> GetByCustomerId(string customerId)
        {
            return _reservations.Where(r => r.CustomerId == customerId).ToList();
        }

        public IEnumerable<Reservation> GetByTableId(string tableId)
        {
            return _reservations.Where(r => r.TableId == tableId).ToList();
        }

        public IEnumerable<Reservation> GetByDate(DateTime date)
        {
            return _reservations.Where(r => r.ReservationTime.Date == date.Date).ToList();
        }

        public IEnumerable<Reservation> GetByStatus(string status)
        {
            return _reservations.Where(r => r.Status == status).ToList();
        }

        public void Add(Reservation reservation)
        {
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation));

            _reservations.Add(reservation);
        }

        public void Update(Reservation reservation)
        {
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation));

            int index = _reservations.FindIndex(r => r.Id == reservation.Id);
            if (index >= 0)
                _reservations[index] = reservation;
        }

        public void Delete(string id)
        {
            var reservation = GetById(id);
            if (reservation != null)
                _reservations.Remove(reservation);
        }

        public bool Exists(string id)
        {
            return _reservations.Any(r => r.Id == id);
        }
    }
}