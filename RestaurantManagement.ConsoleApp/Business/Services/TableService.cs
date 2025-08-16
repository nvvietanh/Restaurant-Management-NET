using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Service cho qu?n l� b�n
    /// </summary>
    internal class TableService : ITableService
    {
        private readonly ITableRepository _tableRepository;

        public TableService(ITableRepository tableRepository)
        {
            _tableRepository = tableRepository ?? throw new ArgumentNullException(nameof(tableRepository));
        }

        public List<Table> GetAllTables()
        {
            return _tableRepository.GetAll().ToList();
        }

        public Table GetTableById(string id)
        {
            return _tableRepository.GetById(id);
        }

        public Table GetTableByNumber(int number)
        {
            return _tableRepository.GetByNumber(number);
        }

        public List<Table> GetTablesByStatus(TableStatus status)
        {
            return _tableRepository.GetByStatus(status).ToList();
        }

        public List<Table> GetAvailableTables()
        {
            return _tableRepository.GetAvailableTables().ToList();
        }

        public List<Table> GetTablesByCapacity(int minCapacity)
        {
            return _tableRepository.GetTablesByCapacity(minCapacity).ToList();
        }

        public Table CreateTable(Table table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (table.Number <= 0)
                throw new ArgumentException("Table number must be positive", nameof(table));

            if (table.Capacity <= 0)
                throw new ArgumentException("Table capacity must be positive", nameof(table));

            if (_tableRepository.ExistsByNumber(table.Number))
                throw new InvalidOperationException($"A table with number {table.Number} already exists");

            _tableRepository.Add(table);
            return table;
        }

        public void UpdateTable(Table table)
        {
            if (table == null)
                throw new ArgumentNullException(nameof(table));

            if (!_tableRepository.Exists(table.Id))
                throw new InvalidOperationException($"Table with ID {table.Id} not found");

            // Check if the table number is already used by another table
            var existingTable = _tableRepository.GetByNumber(table.Number);
            if (existingTable != null && existingTable.Id != table.Id)
                throw new InvalidOperationException($"Table number {table.Number} is already used by another table");

            _tableRepository.Update(table);
        }

        public void ChangeTableStatus(string tableId, TableStatus newStatus)
        {
            var table = _tableRepository.GetById(tableId);
            if (table == null)
                throw new InvalidOperationException($"Table with ID {tableId} not found");

            table.ChangeStatus(newStatus);
            _tableRepository.Update(table);
        }

        public void DeleteTable(string id)
        {
            if (!_tableRepository.Exists(id))
                throw new InvalidOperationException($"Table with ID {id} not found");

            _tableRepository.Delete(id);
        }
    }
}