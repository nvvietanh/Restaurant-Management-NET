using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Services.Contracts
{
    /// <summary>
    /// Service for managing employee data in a restaurant management system.
    /// </summary>
    internal interface IEmployeeService
    {
        void AddEmployee(Employee employee);
        List<Employee> GetAllEmployees();
        List<Employee> SearchByType(Type employeeType);
        List<Employee> SearchByName(string name);
        int GetEmployeeCount();
        
        /// <summary>
        /// Generates a comprehensive report of all employees in the system.
        /// </summary>
        /// <returns>A formatted string containing the employee report.</returns>
        string GenerateEmployeeReport();
    }
}
