using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository for managing customer data.
    /// Provides methods to add, update, delete, and retrieve customer information.
    /// </summary>
    internal class CustomerRepository : ICustomerRepository
    {
        private readonly List<Customer> _customers = new List<Customer>();

        public IEnumerable<Customer> GetAll()
        {
            return new List<Customer>(_customers);
        }

        public Customer GetById(string id)
        {
            return _customers.FirstOrDefault(c => c.Id == id);
        }

        public Customer GetByPhone(string phoneNumber)
        {
            return _customers.FirstOrDefault(c => c.PhoneNumber == phoneNumber);
        }

        public IEnumerable<Customer> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Customer>();

            string searchName = name.ToLower();
            return _customers.Where(c => c.Name.ToLower().Contains(searchName)).ToList();
        }

        public void Add(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            _customers.Add(customer);
        }

        public void Update(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            int index = _customers.FindIndex(c => c.Id == customer.Id);
            if (index >= 0)
                _customers[index] = customer;
        }

        public void Delete(string id)
        {
            var customer = GetById(id);
            if (customer != null)
                _customers.Remove(customer);
        }

        public bool Exists(string id)
        {
            return _customers.Any(c => c.Id == id);
        }

        public bool ExistsByPhone(string phoneNumber)
        {
            return _customers.Any(c => c.PhoneNumber == phoneNumber);
        }
    }
}