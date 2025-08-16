using RestaurantManagement.ConsoleApp.Model;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Factories
{
    /// <summary>
    /// Interface for the Employee Factory
    /// </summary>
    internal interface IEmployeeFactory
    {
        /// <summary>
        /// Creates an employee based on the specified type choice.
        /// </summary>
        /// <param name="typeChoice">The type of employee to create (e.g., "1" for Salaried, "2" for Hourly)</param>
        /// <param name="ssn">The SSN of the employee</param>
        /// <param name="firstName">The first name of the employee</param>
        /// <param name="lastName">The last name of the employee</param>
        /// <returns>The created employee, or null if the type choice is invalid</returns>
        Employee CreateEmployee(string typeChoice, string ssn, string firstName, string lastName);
        
        /// <summary>
        /// Gets the available employee types.
        /// </summary>
        /// <returns>A list of available employee types</returns>
        IEnumerable<string> GetAvailableTypes();
    }
}