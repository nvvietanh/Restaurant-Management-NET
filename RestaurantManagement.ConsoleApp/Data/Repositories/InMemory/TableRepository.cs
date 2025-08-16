using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository cho qu?n l� Table
    /// </summary>
    internal class TableRepository : ITableRepository
    {
        private readonly List<Table> _tables = new List<Table>();

        public IEnumerable<Table> GetAll()
        {
            return new List<Table>(_tables);
        }

        public Table GetById(string id)
        {
            return _tables.FirstOrDefault(t => t.Id == id);
        }

        public Table GetByNumber(int number)
        {
            return _tables.FirstOrDefault(t => t.Number == number);
        }

        public IEnumerable<Table> GetByStatus(TableStatus status)
        {
            return _tables.Where(t => t.Status == status).ToList();
        }

        public IEnumerable<Table> GetAvailableTables()
        {
            return _tables.Where(t => t.Status == TableStatus.Available && t.IsActive).ToList();
        }

        public IEnumerable<Table> GetTablesByCapacity(int minCapacity)
        {
            return _tables.Where(t => t.Capacity >= minCapacity && t.IsActive).ToList();
        }

        public void Add(Table table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            _tables.Add(table);
        }

        public void Update(Table table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            int index = _tables.FindIndex(t => t.Id == table.Id);
            if (index >= 0)
                _tables[index] = table;
        }

        public void Delete(string id)
        {
            var table = GetById(id);
            if (table != null)
                _tables.Remove(table);
        }

        public bool Exists(string id)
        {
            return _tables.Any(t => t.Id == id);
        }

        public bool ExistsByNumber(int number)
        {
            return _tables.Any(t => t.Number == number);
        }
    }
}