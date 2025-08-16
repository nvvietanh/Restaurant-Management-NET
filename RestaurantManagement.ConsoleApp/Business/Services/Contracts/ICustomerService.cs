using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Service for managing customer data in a restaurant management system.
    /// </summary>
    internal interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        Customer GetCustomerById(string id);
        Customer GetCustomerByPhone(string phoneNumber);
        List<Customer> SearchCustomers(string searchTerm);
        Customer CreateCustomer(Customer customer);
        void UpdateCustomer(Customer customer);
        void DeleteCustomer(string id);
        void AddLoyaltyPoints(string customerId, int points);
    }
}