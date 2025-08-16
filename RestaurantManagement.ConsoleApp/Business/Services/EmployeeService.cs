using RestaurantManagement.ConsoleApp.Data.Repositories.InMemory;
using RestaurantManagement.ConsoleApp.Data.Repositories.Contracts;
using RestaurantManagement.ConsoleApp.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RestaurantManagement.ConsoleApp.Business.Services.Contracts;

namespace RestaurantManagement.ConsoleApp.Business.Services
{
    /// <summary>
    /// Provides functionality for managing a collection of employees, including adding employees, retrieving all
    /// employees, searching by type or name, and retrieving the total count of employees.
    /// </summary>
    internal class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeService"/> class.
        /// </summary>
        public EmployeeService() : this(new EmployeeRepository()) { }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmployeeService"/> class with a specified repository.
        /// </summary>
        /// <param name="employeeRepository">The employee repository to use.</param>
        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
        }
        
        /// <summary>
        /// Initializes the service with mock data for testing and demonstration purposes.
        /// </summary>
        public void InitializeMockData()
        {
            try
            {
                // Only add if the repository is empty
                if (GetEmployeeCount() == 0)
                {
                    // Add salaried employees
                    var john = new SalariedEmployee("123456789", "John", "Doe", 0.15, 100000, 50000);
                    john.BirthDate = new DateTime(1990, 5, 15);
                    john.Phone = "0123456789";
                    john.Email = "john@gmail.com";
                    AddEmployee(john);
                    
                    var alice = new SalariedEmployee("111111111", "Alice", "Johnson", 0.20, 150000, 60000);
                    alice.BirthDate = new DateTime(1985, 1, 15);
                    alice.Phone = "0111111111";
                    alice.Email = "alice.johnson@company.com";
                    AddEmployee(alice);
                    
                    var carol = new SalariedEmployee("333333333", "Carol", "Brown", 0.18, 120000, 55000);
                    carol.BirthDate = new DateTime(1988, 3, 25);
                    carol.Phone = "0333333333";
                    carol.Email = "carol.brown@company.com";
                    AddEmployee(carol);
                    
                    // Add hourly employees
                    var bob = new HourlyEmployee("222222222", "Bob", "Williams", 28.75, 45);
                    bob.BirthDate = new DateTime(1990, 2, 20);
                    bob.Phone = "0222222222";
                    bob.Email = "bob.williams@company.com";
                    AddEmployee(bob);
                    
                    var david = new HourlyEmployee("444444444", "David", "Davis", 32.00, 38);
                    david.BirthDate = new DateTime(1992, 4, 30);
                    david.Phone = "0444444444";
                    david.Email = "david.davis@company.com";
                    AddEmployee(david);
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"Error initializing mock data: {ex.Message}");
            }
        }

        /// <summary>
        /// Adds a new employee to the collection.
        /// </summary>
        /// <param name="employee">The employee to add. Cannot be <see langword="null"/>.</param>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="employee"/> is <see langword="null"/>.</exception>
        public void AddEmployee(Employee employee)
        {
            if (employee == null)
                throw new ArgumentNullException(nameof(employee));

            _employeeRepository.Add(employee);
            _employeeRepository.SaveChanges();
        }

        /// <summary>
        /// Retrieves a list of all employees currently stored in the system.
        /// </summary>
        /// <returns>A list of <see cref="Employee"/> objects representing all employees.  The list will be empty if no employees
        /// are available.</returns>
        public List<Employee> GetAllEmployees()
        {
            return _employeeRepository.GetAll().ToList();
        }

        /// <summary>
        /// Searches for employees of the specified type.
        /// </summary>
        /// <param name="employeeType">The <see cref="Type"/> of employees to search for. This parameter cannot be <see langword="null"/>.</param>
        /// <returns>A list of <see cref="Employee"/> objects that match the specified type. Returns an empty list if no
        /// employees of the specified type are found.</returns>
        /// <exception cref="ArgumentNullException">Thrown if <paramref name="employeeType"/> is <see langword="null"/>.</exception>
        public List<Employee> SearchByType(Type employeeType)
        {
            if (employeeType == null)
                throw new ArgumentNullException(nameof(employeeType));

            return _employeeRepository.GetEmployeesByType(employeeType).ToList();
        }

        /// <summary>
        /// Searches for employees whose first name, last name, or full name contains the specified search term.
        /// </summary>
        /// <remarks>The search is performed in a case-insensitive manner and matches are found if the
        /// specified name is contained  within the first name, last name, or the full name (first name followed by last
        /// name) of an employee.</remarks>
        /// <param name="name">The name or partial name to search for. This parameter is case-insensitive and cannot be null, empty, or
        /// whitespace.</param>
        /// <returns>A list of <see cref="Employee"/> objects that match the search criteria. Returns an empty list if no
        /// matches are found or if <paramref name="name"/> is null, empty, or whitespace.</returns>
        public List<Employee> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return new List<Employee>();

            return _employeeRepository.SearchEmployeesByName(name).ToList();
        }

        /// <summary>
        /// Gets the total number of employees currently in the collection.
        /// </summary>
        /// <returns>The total count of employees as an integer.</returns>
        public int GetEmployeeCount()
        {
            return _employeeRepository.GetEmployeeCount();
        }

        /// <summary>
        /// Generates a comprehensive report of all employees in the system.
        /// </summary>
        /// <returns>A formatted string containing the employee report.</returns>
        public string GenerateEmployeeReport()
        {
            var employees = GetAllEmployees();
            
            StringBuilder report = new StringBuilder();
            
            // Header
            report.AppendLine("==================================================");
            report.AppendLine("              EMPLOYEE REPORT                     ");
            report.AppendLine("==================================================");
            report.AppendLine($"Report Date: {DateTime.Now:dd/MM/yyyy HH:mm}");
            report.AppendLine($"Total Employees: {employees.Count}");
            report.AppendLine("==================================================");
            report.AppendLine();
            
            if (employees.Count == 0)
            {
                report.AppendLine("No employees found in the system.");
                return report.ToString();
            }
            
            // Summary by type
            var salariedCount = employees.Count(e => e is SalariedEmployee);
            var hourlyCount = employees.Count(e => e is HourlyEmployee);
            
            report.AppendLine("EMPLOYEE TYPE SUMMARY:");
            report.AppendLine($"- Salaried Employees: {salariedCount}");
            report.AppendLine($"- Hourly Employees: {hourlyCount}");
            report.AppendLine();
            
            // Detailed employee listing
            report.AppendLine("DETAILED EMPLOYEE LISTING:");
            report.AppendLine("--------------------------------------------------");
            
            double totalSalary = 0;
            double maxSalary = 0;
            double minSalary = double.MaxValue;
            
            for (int i = 0; i < employees.Count; i++)
            {
                var emp = employees[i];
                report.AppendLine($"Employee #{i + 1}: {emp.GetEmployeeType()}");
                report.AppendLine($"SSN: {emp.SSN}");
                report.AppendLine($"Name: {emp.FirstName} {emp.LastName}");
                report.AppendLine($"Birth Date: {emp.BirthDate:dd/MM/yyyy}");
                report.AppendLine($"Contact: {emp.Phone} | {emp.Email}");
                
                // Type-specific details and earnings calculation
                double earnings = emp.CalculateEarnings();
                
                if (emp is SalariedEmployee salaried)
                {
                    report.AppendLine($"Basic Salary: ${salaried.BasicSalary:F2}");
                    report.AppendLine($"Commission Rate: {salaried.CommissionRate:P2}");
                    report.AppendLine($"Gross Sales: ${salaried.GrossSales:F2}");
                    report.AppendLine($"Total Earnings: ${earnings:F2}");
                }
                else if (emp is HourlyEmployee hourly)
                {
                    report.AppendLine($"Hourly Wage: ${hourly.Wage:F2}/hour");
                    report.AppendLine($"Working Hours: {hourly.WorkingHour:F2} hours");
                    report.AppendLine($"Total Earnings: ${earnings:F2}");
                }
                
                report.AppendLine("--------------------------------------------------");
                
                // Update salary statistics
                totalSalary += earnings;
                if (earnings > maxSalary) maxSalary = earnings;
                if (earnings < minSalary) minSalary = earnings;
            }
            
            // Financial summary
            double averageSalary = totalSalary / employees.Count;
            
            report.AppendLine();
            report.AppendLine("FINANCIAL SUMMARY:");
            report.AppendLine($"Total Salary Expenditure: ${totalSalary:F2}");
            report.AppendLine($"Average Salary: ${averageSalary:F2}");
            report.AppendLine($"Maximum Salary: ${maxSalary:F2}");
            report.AppendLine($"Minimum Salary: ${minSalary:F2}");
            report.AppendLine("==================================================");
            
            return report.ToString();
        }
    }
}
