using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface cho Table
    /// </summary>
    internal interface ITableRepository
    {
        IEnumerable<Table> GetAll();
        Table GetById(string id);
        Table GetByNumber(int number);
        IEnumerable<Table> GetByStatus(TableStatus status);
        IEnumerable<Table> GetAvailableTables();
        IEnumerable<Table> GetTablesByCapacity(int minCapacity);
        void Add(Table table);
        void Update(Table table);
        void Delete(string id);
        bool Exists(string id);
        bool ExistsByNumber(int number);
    }
}