using RestaurantManagement.ConsoleApp.Data.Ef;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Ef
{
    internal class TableRepositoryEf : EfRepository<Table>, ITableRepository
    {
        public TableRepositoryEf(RestaurantDbContext db) : base(db) { }

        public Table GetByNumber(int number)
        {
            return _set.FirstOrDefault(t => t.Number == number);
        }

        public IEnumerable<Table> GetByStatus(TableStatus status)
        {
            return _set.Where(t => t.Status == status).ToList();
        }

        public IEnumerable<Table> GetAvailableTables()
        {
            return _set.Where(t => t.Status == TableStatus.Available && t.IsActive).ToList();
        }

        public IEnumerable<Table> GetTablesByCapacity(int minCapacity)
        {
            return _set.Where(t => t.Capacity >= minCapacity && t.IsActive).ToList();
        }

        public void Delete(string id)
        {
            DeleteById(id);
        }

        public bool Exists(string id)
        {
            return _set.Any(t => t.Id == id);
        }

        public bool ExistsByNumber(int number)
        {
            return _set.Any(t => t.Number == number);
        }
    }
}
