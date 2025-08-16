using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.InMemory
{
    /// <summary>
    /// Repository for managing employee data.
    /// Provides methods to add, update, delete, and retrieve employee information.
    /// </summary>
    internal class EmployeeRepository : InMemoryRepository<Employee>, IEmployeeRepository
    {
        public IEnumerable<Employee> GetEmployeesByType(Type employeeType)
        {
            if (employeeType == null)
                throw new ArgumentNullException(nameof(employeeType));

            return _entities.Where(e => e.GetType() == employeeType).ToList();
        }

        public IEnumerable<Employee> SearchEmployeesByName(string searchName)
        {
            if (string.IsNullOrWhiteSpace(searchName))
                return new List<Employee>();

            string lowercaseSearchName = searchName.ToLower();

            return _entities.Where(e =>
                e.FirstName.ToLower().Contains(lowercaseSearchName) ||
                e.LastName.ToLower().Contains(lowercaseSearchName) ||
                (e.FirstName + " " + e.LastName).ToLower().Contains(lowercaseSearchName)
            ).ToList();
        }

        public int GetEmployeeCount()
        {
            return _entities.Count;
        }

        public override Employee GetById(string id)
        {
            return _entities.FirstOrDefault(e => e.SSN == id);
        }

        public override void DeleteById(string id)
        {
            var employee = GetById(id);
            if (employee != null)
            {
                Delete(employee);
            }
        }
    }
}