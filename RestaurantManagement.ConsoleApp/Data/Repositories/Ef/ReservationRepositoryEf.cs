using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class ReservationRepositoryEf : EfRepository<Reservation>, IReservationRepository
    {
        public ReservationRepositoryEf(RestaurantDbContext db) : base(db) { }

        public IEnumerable<Reservation> GetByCustomerId(string customerId)
        {
            return _set.Where(r => r.CustomerId == customerId).ToList();
        }

        public IEnumerable<Reservation> GetByTableId(string tableId)
        {
            return _set.Where(r => r.TableId == tableId).ToList();
        }

        public IEnumerable<Reservation> GetByDate(DateTime date)
        {
            var d = date.Date;
            return _set.Where(r => r.ReservationTime.Date == d).ToList();
        }

        public IEnumerable<Reservation> GetByStatus(string status)
        {
            return _set.Where(r => r.Status == status).ToList();
        }

        public bool Exists(string id)
        {
            return _set.Any(r => r.Id == id);
        }

        public void Delete(string id)
        {
            DeleteById(id);
        }
    }
}
