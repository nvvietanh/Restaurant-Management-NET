using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestaurantManagement.ConsoleApp.Data.Repositories.Contracts
{
    /// <summary>
    /// Repository interface for Employee entities
    /// </summary>
    internal interface IEmployeeRepository : IRepository<Employee>
    {
        // Employee-specific methods
        IEnumerable<Employee> GetEmployeesByType(Type employeeType);
        IEnumerable<Employee> SearchEmployeesByName(string searchName);
        int GetEmployeeCount();
    }
}