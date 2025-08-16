using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantManagement.ConsoleApp.Model
{
    /// <summary>
    /// Represents an employee who is compensated based on an hourly wage.
    /// </summary>
    /// <remarks>This class extends the <see cref="Employee"/> base class to include properties and methods
    /// specific to hourly employees, such as hourly wage and working hours.</remarks>
    public class HourlyEmployee : Employee // public for EF
    {
        // Properties

        // Private fields
        private double _wage;
        private double _workingHour;

        /// <summary>
        /// Gets or sets the hourly wage of an employee.
        /// </summary>
        public double Wage
        {
            get => _wage;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Wage cannot be negative");
                _wage = value;
            }
        }

        /// <summary>
        /// Gets or sets the number of working hours.
        /// </summary>
        public double WorkingHour
        {
            get => _workingHour;
            set
            {
                _workingHour = value;
            }
        }

        // Constructors
        public HourlyEmployee() : base() { }

        public HourlyEmployee(string ssn, string firstName, string lastName) : base(ssn, firstName, lastName)
        { }

        public HourlyEmployee(string ssn, string firstName, string lastName, double wage, double workingHour)
            : base(ssn, firstName, lastName)
        {
            Wage = wage;
            WorkingHour = workingHour;
        }

        public override void Display()
        {
            Console.WriteLine("=== Hourly Employee Information ===");
            Console.WriteLine(ToString());
            Console.WriteLine($"Total Earnings: ${CalculateEarnings():F2}");
            Console.WriteLine("===================================");
        }

        public override string GetEmployeeType()
        {
            return "Hourly";
        }

        /// <summary>
        /// Calculates the total earnings for this hourly employee.
        /// Implements overtime calculation rules: standard rate for the first 40 hours,
        /// and 1.5x rate for any hours over 40.
        /// </summary>
        /// <returns>The calculated total earnings based on wage and working hours.</returns>
        public override double CalculateEarnings()
        {
            // Business rule: Standard 40 hours, overtime pays 1.5x
            if (WorkingHour <= 40)
            {
                return Wage * WorkingHour;
            }
            else
            {
                return (40 * Wage) + ((WorkingHour - 40) * Wage * 1.5);
            }
        }

        /// <summary>
        /// Returns a string representation of the current object, including wage and working hours details.
        /// </summary>
        /// <returns>A string that represents the current object, formatted to include the wage in dollars per hour and the
        /// number of working hours.</returns>
        public override string ToString()
        {
            return base.ToString() + $", Wage: ${Wage:F2}/hour, Working Hours: {WorkingHour}";
        }
    }
}
