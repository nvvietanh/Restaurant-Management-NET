using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface for managing customer data.
    /// </summary>
    internal interface ICustomerRepository
    {
        IEnumerable<Customer> GetAll();
        Customer GetById(string id);
        Customer GetByPhone(string phoneNumber);
        IEnumerable<Customer> SearchByName(string name);
        void Add(Customer customer);
        void Update(Customer customer);
        void Delete(string id);
        bool Exists(string id);
        bool ExistsByPhone(string phoneNumber);
    }
}