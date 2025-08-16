using RestaurantManagement.ConsoleApp.Business.Services.Contracts;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model.Restaurant;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Service for managing customer data in a restaurant management system.
    /// Provides methods to create, update, delete, and retrieve customer information.
    /// </summary>
    internal class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository ?? throw new ArgumentNullException(nameof(customerRepository));
        }

        public List<Customer> GetAllCustomers()
        {
            return _customerRepository.GetAll().ToList();
        }

        public Customer GetCustomerById(string id)
        {
            return _customerRepository.GetById(id);
        }

        public Customer GetCustomerByPhone(string phoneNumber)
        {
            return _customerRepository.GetByPhone(phoneNumber);
        }

        public List<Customer> SearchCustomers(string searchTerm)
        {
            return _customerRepository.SearchByName(searchTerm).ToList();
        }

        public Customer CreateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (string.IsNullOrWhiteSpace(customer.Name))
                throw new ArgumentException("Customer name cannot be empty", nameof(customer));

            if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
                throw new ArgumentException("Customer phone number cannot be empty", nameof(customer));

            if (_customerRepository.ExistsByPhone(customer.PhoneNumber))
                throw new InvalidOperationException($"A customer with phone number {customer.PhoneNumber} already exists");

            _customerRepository.Add(customer);
            return customer;
        }

        public void UpdateCustomer(Customer customer)
        {
            if (customer == null)
                throw new ArgumentNullException(nameof(customer));

            if (!_customerRepository.Exists(customer.Id))
                throw new InvalidOperationException($"Customer with ID {customer.Id} not found");

            // Check if the phone number is already used by another customer
            var existingCustomer = _customerRepository.GetByPhone(customer.PhoneNumber);
            if (existingCustomer != null && existingCustomer.Id != customer.Id)
                throw new InvalidOperationException($"Phone number {customer.PhoneNumber} is already used by another customer");

            _customerRepository.Update(customer);
        }

        public void DeleteCustomer(string id)
        {
            if (!_customerRepository.Exists(id))
                throw new InvalidOperationException($"Customer with ID {id} not found");

            _customerRepository.Delete(id);
        }

        public void AddLoyaltyPoints(string customerId, int points)
        {
            if (points <= 0)
                throw new ArgumentException("Points must be greater than zero", nameof(points));

            var customer = _customerRepository.GetById(customerId);
            if (customer == null)
                throw new InvalidOperationException($"Customer with ID {customerId} not found");

            customer.AddLoyaltyPoints(points);
            _customerRepository.Update(customer);
        }
    }
}