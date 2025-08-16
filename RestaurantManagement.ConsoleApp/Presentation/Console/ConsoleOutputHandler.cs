using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;

namespace RestaurantManagement.ConsoleApp.Presentation.Console
{
    /// <summary>
    /// Unified console output handler for all display operations
    /// Implements IConsoleOutputHandler - follows Dependency Inversion Principle
    /// </summary>
    internal class ConsoleOutputHandler : IConsoleOutputHandler
    {

        public ConsoleOutputHandler()
        {
            // Constructor can be used for any initialization if needed
            // set output encoding to UTF-8
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
        }

        public void ClearAndReset()
        {
            System.Console.Clear();
            System.Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Console.InputEncoding = System.Text.Encoding.UTF8;
        }
        
        public void DisplayMenu()
        {
            ClearAndReset();
            System.Console.WriteLine("========= Assigment 6 - EmployeeManagement =========");
            System.Console.WriteLine("1. Import Employee.");
            System.Console.WriteLine("2. Display Employees Information.");
            System.Console.WriteLine("3. Search Employee.");
            System.Console.WriteLine("4. Generate Employee Report.");
            System.Console.WriteLine("5. Exit");
            System.Console.Write("Enter Menu Option Number: ");
        }

        public void DisplayEmployeeTypeMenu()
        {
            ClearAndReset();
            System.Console.WriteLine("========= Import Employee =========");
            System.Console.WriteLine("1. Salaried Employee.");
            System.Console.WriteLine("2. Hourly Employee.");
            System.Console.Write("Enter Menu Option Number: ");
        }

        public void DisplaySearchMenu()
        {
            ClearAndReset();
            System.Console.WriteLine("========= Search Employee =========");
            System.Console.WriteLine("Select Search Option:");
            System.Console.WriteLine("1. By Employee Type");
            System.Console.WriteLine("2. By Employee Name");
            System.Console.Write("Enter Menu Option Number: ");
        }

        public void DisplaySearchByTypeMenu()
        {
            ClearAndReset();
            System.Console.WriteLine("========= Search Employees by Type =========");
            System.Console.WriteLine("Select Employee Type:");
            System.Console.WriteLine("1. Salaried");
            System.Console.WriteLine("2. Hourly");
            System.Console.Write("Enter Employee Type: ");
        }

        public void DisplayAllEmployees(List<Employee> employees)
        {
            ClearAndReset();
            System.Console.WriteLine("========= All Employees =========");
            
            if (employees == null || employees.Count == 0)
            {
                System.Console.WriteLine("No employees found.");
                return;
            }

            // Display each employee's details
            for (int i = 0; i < employees.Count; i++)
            {
                var employee = employees[i];
                System.Console.WriteLine($"\nEmployee #{i + 1} Details:");
                System.Console.WriteLine(new string('-', 50));

                System.Console.WriteLine($"Employee Type: {employee.GetEmployeeType()}");

                // Display employee information using ToString method
                System.Console.WriteLine(string.Join("\n", employee.ToString().Split(", ")));

                // Display salary information using polymorphism
                //System.Console.WriteLine($"Salary Information: {employee.GetSalaryDisplayInfo()}");

                // Display specific details based on employee type
                //if (employee is SalariedEmployee salariedEmployee)
                //{
                //    System.Console.WriteLine($"Employee Type: Salaried Employee");
                //    System.Console.WriteLine($"Basic Salary: ${salariedEmployee.BasicSalary:F2}");
                //    System.Console.WriteLine($"Commission Rate: {salariedEmployee.CommissionRate:P2}");
                //    System.Console.WriteLine($"Gross Sales: ${salariedEmployee.GrossSales:F2}");
                //    System.Console.WriteLine($"Earnings: ${salariedEmployee.CalculateEarnings():F2}");
                //}
                //else if (employee is HourlyEmployee hourlyEmployee)
                //{
                //    System.Console.WriteLine($"Employee Type: Hourly Employee");
                //    System.Console.WriteLine($"Hourly Wage: ${hourlyEmployee.Wage:F2}");
                //    System.Console.WriteLine($"Working Hours: {hourlyEmployee.WorkingHour:F2}");
                //    System.Console.WriteLine($"Earnings: ${hourlyEmployee.CalculateEarnings():F2}");
                //}
                
                System.Console.WriteLine(new string('-', 50));
            }
        }

        public void DisplayEmployeesByTypeTable(List<Employee> employees, string typeName)
        {
            ClearAndReset();
            System.Console.WriteLine($"\n========= {typeName} Employees =========");
            if (employees.Count == 0)
            {
                System.Console.WriteLine($"No {typeName.ToLower()} employees found.");
                return;
            }

            DisplayEmployeesTable(employees);
        }

        public void DisplaySearchResultsTable(List<Employee> employees, string searchTerm)
        {
            if (employees.Count == 0)
            {
                System.Console.WriteLine($"No employees found with name containing '{searchTerm}'.");
                return;
            }
            ClearAndReset();
            System.Console.WriteLine($"\n========= Found {employees.Count} Employee(s) =========");
            DisplayEmployeesTable(employees);
        }

        private void DisplayEmployeesTable(List<Employee> employees)
        {
            // Header
            System.Console.WriteLine();
            System.Console.WriteLine($"{"No.",-4} {"Type",-9} {"SSN",-12} {"Name",-25} {"Birth Date",-12} {"Phone",-15} {"Email",-25} {"Basic Salary",-12} {"Commission",-10} {"Gross Sales",-12} {"Wage",-8} {"Working Hour",-13}");
            System.Console.WriteLine(new string('-', 4) + " " + new string('-', 9) + " " + new string('-', 12) + " " + new string('-', 25) + " " + new string('-', 12) + " " + new string('-', 15) + " " + new string('-', 25) + " " + new string('-', 12) + " " + new string('-', 10) + " " + new string('-', 12) + " " + new string('-', 8) + " " + new string('-', 13));

            // Data rows
            for (int i = 0; i < employees.Count; i++)
            {
                try
                {
                    var emp = employees[i];
                    if (emp != null)
                    {
                        string type = emp.GetEmployeeType();
                        string name = $"{emp.FirstName} {emp.LastName}";
                        string birthDate = emp.BirthDate.ToString("dd/MM/yyyy");
                        string basicSalary = emp is SalariedEmployee se ? se.BasicSalary.ToString("F2") : "";
                        string commission = emp is SalariedEmployee se2 ? se2.CommissionRate.ToString("P2") : "";
                        string grossSales = emp is SalariedEmployee se3 ? se3.GrossSales.ToString("F2") : "";
                        string wage = emp is HourlyEmployee he ? he.Wage.ToString("F2") : "";
                        string workingHour = emp is HourlyEmployee he2 ? he2.WorkingHour.ToString("F2") : "";

                        System.Console.WriteLine($"{i + 1,-4} {type,-9} {emp.SSN,-12} {name,-25} {birthDate,-12} {emp.Phone,-15} {emp.Email,-25} {basicSalary,-12} {commission,-10} {grossSales,-12} {wage,-8} {workingHour,-13}");
                    }
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine($"{i + 1,-4} {"Error",-9} Error displaying employee data: {ex.Message}");
                }
            }
            System.Console.WriteLine();
        }

        public void DisplayMessage(string message)
        {
            System.Console.WriteLine(message);
        }

        public void DisplayError(string errorMessage)
        {
            System.Console.WriteLine($"Error: {errorMessage}");
        }

        public void DisplayHeader(string header)
        {
            ClearAndReset();
            System.Console.WriteLine($"========= {header} =========");
        }

        /// <summary>
        /// Displays an employee report to the console.
        /// </summary>
        /// <param name="report">The formatted report text to display.</param>
        public void DisplayEmployeeReport(string report)
        {
            ClearAndReset();
            System.Console.WriteLine(report);
        }
    }
}
