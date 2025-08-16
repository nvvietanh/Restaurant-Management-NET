using RestaurantManagement.ConsoleApp.Model;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Presentation.Console
{
    /// <summary>
    /// Defines methods for handling console output, including displaying menus, employee data, and messages.
    /// </summary>
    internal interface IConsoleOutputHandler
    {
        // Menu display methods
        void DisplayMenu();
        void DisplayEmployeeTypeMenu();
        void DisplaySearchMenu();
        void DisplaySearchByTypeMenu();
        void DisplayHeader(string header);

        // Employee display methods
        void DisplayAllEmployees(List<Employee> employees);
        void DisplayEmployeesByTypeTable(List<Employee> employees, string typeName);
        void DisplaySearchResultsTable(List<Employee> employees, string searchTerm);

        // Message display methods
        void DisplayMessage(string message);
        void DisplayError(string errorMessage);

        /// <summary>
        /// Displays an employee report to the console.
        /// </summary>
        /// <param name="report">The formatted report text to display.</param>
        void DisplayEmployeeReport(string report);

        /// <summary>
        /// Clears the console and resets the encoding to support Unicode.
        /// </summary>
        void ClearAndReset();
    }
}
