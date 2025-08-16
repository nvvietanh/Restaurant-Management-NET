using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Service interface cho qu?n l� b�n
    /// </summary>
    internal interface ITableService
    {
        List<Table> GetAllTables();
        Table GetTableById(string id);
        Table GetTableByNumber(int number);
        List<Table> GetTablesByStatus(TableStatus status);
        List<Table> GetAvailableTables();
        List<Table> GetTablesByCapacity(int minCapacity);
        Table CreateTable(Table table);
        void UpdateTable(Table table);
        void ChangeTableStatus(string tableId, TableStatus newStatus);
        void DeleteTable(string id);
    }
}