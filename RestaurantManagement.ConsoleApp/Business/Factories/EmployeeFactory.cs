using RestaurantManagement.ConsoleApp.Model;
using RestaurantManagement.ConsoleApp.Presentation.Console;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Business.Factories
{
    /// <summary>
    /// Factory class responsible for creating different types of employees.
    /// Implements the Factory Pattern to centralize employee creation logic.
    /// </summary>
    internal class EmployeeFactory : IEmployeeFactory
    {
        private readonly IConsoleInputHandler _inputHandler;
        private readonly Dictionary<string, Func<string, string, string, Employee>> _employeeCreators;

        public EmployeeFactory(IConsoleInputHandler inputHandler)
        {
            _inputHandler = inputHandler ?? throw new ArgumentNullException(nameof(inputHandler));
            
            // Register employee types with their creation functions
            _employeeCreators = new Dictionary<string, Func<string, string, string, Employee>>
            {
                { "1", CreateSalariedEmployee },
                { "2", CreateHourlyEmployee }
            };
        }

        /// <summary>
        /// Creates an employee based on the specified type choice.
        /// </summary>
        /// <param name="typeChoice">The type of employee to create (e.g., "1" for Salaried, "2" for Hourly)</param>
        /// <param name="ssn">The SSN of the employee</param>
        /// <param name="firstName">The first name of the employee</param>
        /// <param name="lastName">The last name of the employee</param>
        /// <returns>The created employee, or null if the type choice is invalid</returns>
        public Employee CreateEmployee(string typeChoice, string ssn, string firstName, string lastName)
        {
            if (_employeeCreators.TryGetValue(typeChoice, out var creatorFunc))
            {
                return creatorFunc(ssn, firstName, lastName);
            }
            
            return null;
        }

        /// <summary>
        /// Gets the available employee types.
        /// </summary>
        /// <returns>A list of available employee types</returns>
        public IEnumerable<string> GetAvailableTypes()
        {
            return _employeeCreators.Keys;
        }

        private SalariedEmployee CreateSalariedEmployee(string ssn, string firstName, string lastName)
        {
            try
            {
                double basicSalary = _inputHandler.GetValidDouble("Enter Basic Salary: $", minValue: 0);
                double commissionRate = _inputHandler.GetValidDouble("Enter Commission Rate (0.0 to 1.0): ", minValue: 0, maxValue: 1.0);
                double grossSales = _inputHandler.GetValidDouble("Enter Gross Sales: $", minValue: 0);
                
                return new SalariedEmployee(ssn, firstName, lastName, commissionRate, grossSales, basicSalary);
            }
            catch (Exception)
            {
                // Error handling will be done at the controller level
                throw;
            }
        }

        private HourlyEmployee CreateHourlyEmployee(string ssn, string firstName, string lastName)
        {
            try
            {
                double wage = _inputHandler.GetValidDouble("Enter Hourly Wage: $", minValue: 0);
                double workingHour = _inputHandler.GetValidDouble("Enter Working Hours: ", minValue: 0, maxValue: 168);
                
                return new HourlyEmployee(ssn, firstName, lastName, wage, workingHour);
            }
            catch (Exception)
            {
                // Error handling will be done at the controller level
                throw;
            }
        }
    }
}