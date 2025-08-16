using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagement.ConsoleApp.Model
{
    /// <summary>
    /// Represents a salaried employee who earns a fixed basic salary and additional earnings based on a commission rate
    /// and gross sales.
    /// </summary>
    /// <remarks>This class extends the <see cref="Employee"/> base class to include additional properties and
    /// methods specific to salaried employees. Salaried employees have a basic salary, a commission rate, and gross
    /// sales.</remarks>
    public class SalariedEmployee : Employee
    {
        // Private fields
        private double _commissionRate; // Commission rate as a percentage (0 to 1.0)
        private double _grossSales;     // Total gross sales amount
        private double _basicSalary;    // Basic salary of the salaried employee

        // Properties

        /// <summary>
        /// Gets or sets the commission rate.
        /// </summary>
        public double CommissionRate
        {
            get => _commissionRate;
            set
            {
                if (value < 0 || value > 1.0)
                    throw new ArgumentException("Commission rate must be between 0 and 1.0");
                _commissionRate = value;
            }
        }

        /// <summary>
        /// Gets or sets the gross sales amount.
        /// </summary>
        public double GrossSales
        {
            get => _grossSales;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Gross sales cannot be negative");
                _grossSales = value;
            }
        }

        /// <summary>
        /// Gets or sets the basic salary of the salaried employee.
        /// </summary>
        public double BasicSalary
        {
            get => _basicSalary;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Basic salary cannot be negative");
                _basicSalary = value;
            }
        }

        // Constructors

        public SalariedEmployee() : base() { }

        public SalariedEmployee(string ssn, string firstName, string lastName) : base(ssn, firstName, lastName)
        { }

        /// <summary>
        /// Constructs a new instance of the <see cref="SalariedEmployee"/> class with specified parameters.
        /// </summary>
        /// <param name="ssn"></param>
        /// <param name="firstName"></param>
        /// <param name="lastName"></param>
        /// <param name="commissionRate"></param>
        /// <param name="grossSales"></param>
        /// <param name="basicSalary"></param>
        public SalariedEmployee(string ssn, string firstName, string lastName, double commissionRate, double grossSales, double basicSalary)
            : base(ssn, firstName, lastName)
        {
            CommissionRate = commissionRate;
            GrossSales = grossSales;
            BasicSalary = basicSalary;
        }

        public override void Display()
        {
            Console.WriteLine("=== Salaried Employee Information ===");
            Console.WriteLine(ToString());
            Console.WriteLine($"Total Earnings: ${CalculateEarnings():F2}");
            Console.WriteLine("===================================");
        }

        public override string GetEmployeeType()
        {
            return "Salaried";
        }

        /// <summary>
        /// Calculates the total earnings for this salaried employee.
        /// Calculation is based on basic salary plus commission on gross sales.
        /// </summary>
        /// <returns>The calculated total earnings as the sum of basic salary and commission.</returns>
        public override double CalculateEarnings()
        {
            // Calculate earnings as basic salary plus commission on gross sales
            return BasicSalary + (CommissionRate * GrossSales);
        }

        public override string ToString()
        {
            return base.ToString() + $", Commission Rate: {CommissionRate:P2}, Gross Sales: ${GrossSales:F2}, Basic Salary: ${BasicSalary:F2}";
        }
    }
}
