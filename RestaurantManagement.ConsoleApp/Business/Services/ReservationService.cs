using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Service cho qu?n l� ??t b�n
    /// </summary>
    internal class ReservationService : IReservationService
    {
        private readonly IReservationRepository _reservationRepository;
        private readonly ITableRepository _tableRepository;
        private readonly ICustomerRepository _customerRepository;

        public ReservationService(
            IReservationRepository reservationRepository,
            ITableRepository tableRepository,
            ICustomerRepository customerRepository)
        {
            _reservationRepository = reservationRepository ?? throw new ArgumentNullException(nameof(reservationRepository));
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
        }

        public List<Reservation> GetAllReservations()
        {
            return _reservationRepository.GetAll().ToList();
        }

        public Reservation GetReservationById(string id)
        {
            return _reservationRepository.GetById(id);
        }

        public List<Reservation> GetReservationsByCustomer(string customerId)
        {
            return _reservationRepository.GetByCustomerId(customerId).ToList();
        }

        public List<Reservation> GetReservationsByTable(string tableId)
        {
            return _reservationRepository.GetByTableId(tableId).ToList();
        }

        public List<Reservation> GetReservationsByDate(DateTime date)
        {
            return _reservationRepository.GetByDate(date).ToList();
        }

        public List<Table> GetAvailableTables(DateTime reservationTime, int partySize)
        {
            // Get all tables with sufficient capacity
            var eligibleTables = _tableRepository.GetTablesByCapacity(partySize).Where(t => t.IsActive).ToList();

            // Filter out tables that are not available at the specified time
            var availableTables = new List<Table>();
            foreach (var table in eligibleTables)
            {
                if (IsTableAvailable(table.Id, reservationTime))
                {
                    availableTables.Add(table);
                }
            }

            return availableTables;
        }

        public bool IsTableAvailable(string tableId, DateTime reservationTime)
        {
            // Check if table exists and is active
            var table = _tableRepository.GetById(tableId);
            if (table == null || !table.IsActive)
                return false;

            // Check if table is already reserved for the given time
            var tableReservations = _reservationRepository.GetByTableId(tableId).ToList();
            foreach (var existingReservation in tableReservations)
            {
                // Skip cancelled reservations
                if (existingReservation.Status == "Cancelled")
                    continue;

                // Assume a reservation lasts 2 hours
                DateTime existingStart = existingReservation.ReservationTime;
                DateTime existingEnd = existingStart.AddHours(2);
                DateTime newStart = reservationTime;
                DateTime newEnd = newStart.AddHours(2);

                // Check for overlap
                if (newStart < existingEnd && existingStart < newEnd)
                {
                    return false;
                }
            }

            return true;
        }

        public Reservation CreateReservation(string customerId, string tableId, DateTime reservationTime, int guestCount)
        {
            if (reservationTime < DateTime.Now)
                throw new ArgumentException("Reservation time cannot be in the past");

            // Validate customer exists
            if (!_customerRepository.Exists(customerId))
                throw new InvalidOperationException($"Customer with ID {customerId} not found");

            // Validate table exists
            if (!_tableRepository.Exists(tableId))
                throw new InvalidOperationException($"Table with ID {tableId} not found");

            // Check if table is available
            if (!IsTableAvailable(tableId, reservationTime))
                throw new InvalidOperationException($"Table with ID {tableId} is not available at the requested time");

            // Create reservation
            var reservation = new Reservation(customerId, tableId, reservationTime, guestCount);
            _reservationRepository.Add(reservation);
            
            return reservation;
        }

        public void UpdateReservation(Reservation reservation)
        {
            if (reservation == null)
                throw new ArgumentNullException(nameof(reservation));

            if (!_reservationRepository.Exists(reservation.Id))
                throw new InvalidOperationException($"Reservation with ID {reservation.Id} not found");

            _reservationRepository.Update(reservation);
        }

        public void ConfirmReservation(string reservationId)
        {
            var reservation = _reservationRepository.GetById(reservationId);
            if (reservation == null)
                throw new InvalidOperationException($"Reservation with ID {reservationId} not found");

            if (reservation.Status != "Pending")
                throw new InvalidOperationException($"Reservation with ID {reservationId} is not in a Pending state");

            reservation.Confirm();
            _reservationRepository.Update(reservation);
            
            // Update table status to Reserved
            var table = _tableRepository.GetById(reservation.TableId);
            if (table != null)
            {
                table.ChangeStatus(TableStatus.Reserved);
                _tableRepository.Update(table);
            }
        }

        public void CheckInReservation(string reservationId)
        {
            var reservation = _reservationRepository.GetById(reservationId);
            if (reservation == null)
                throw new InvalidOperationException($"Reservation with ID {reservationId} not found");

            if (reservation.Status != "Confirmed")
                throw new InvalidOperationException($"Reservation with ID {reservationId} is not in a Confirmed state");

            reservation.CheckIn();
            _reservationRepository.Update(reservation);
            
            // Update table status to Occupied
            var table = _tableRepository.GetById(reservation.TableId);
            if (table != null)
            {
                table.ChangeStatus(TableStatus.Occupied);
                _tableRepository.Update(table);
            }
        }

        public void CompleteReservation(string reservationId)
        {
            var reservation = _reservationRepository.GetById(reservationId);
            if (reservation == null)
                throw new InvalidOperationException($"Reservation with ID {reservationId} not found");

            if (reservation.Status != "CheckedIn")
                throw new InvalidOperationException($"Reservation with ID {reservationId} is not in a CheckedIn state");

            reservation.Complete();
            _reservationRepository.Update(reservation);
            
            // Update table status to Dirty
            var table = _tableRepository.GetById(reservation.TableId);
            if (table != null)
            {
                table.ChangeStatus(TableStatus.Dirty);
                _tableRepository.Update(table);
            }
        }

        public void CancelReservation(string reservationId)
        {
            var reservation = _reservationRepository.GetById(reservationId);
            if (reservation == null)
                throw new InvalidOperationException($"Reservation with ID {reservationId} not found");

            if (reservation.Status == "Completed" || reservation.Status == "Cancelled")
                throw new InvalidOperationException($"Reservation with ID {reservationId} cannot be cancelled");

            reservation.Cancel();
            _reservationRepository.Update(reservation);
            
            // Update table status to Available if needed
            if (reservation.Status == "Confirmed")
            {
                var table = _tableRepository.GetById(reservation.TableId);
                if (table != null && table.Status == TableStatus.Reserved)
                {
                    table.ChangeStatus(TableStatus.Available);
                    _tableRepository.Update(table);
                }
            }
        }
    }
}