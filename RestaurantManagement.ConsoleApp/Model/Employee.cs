using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace RestaurantManagement.ConsoleApp.Model
{
    /// <summary>
    /// Abstract base class representing an Employee in the payroll system.
    /// Responsibilities:
    /// - Encapsulates common employee data (SSN, Name, Contact Information)
    /// - Provides template methods for polymorphic behavior
    /// </summary>
    public abstract class Employee // changed to public for EF
    {
        public string Id { get; set; } = Guid.NewGuid().ToString(); // EF primary key

        // Private fields
        private string _ssn;
        private string _firstName;
        private string _lastName;
        private DateTime _birthDate;
        private string _phone;
        private string _email;

        // Properties with validation

        /// <summary>
        /// Gets or sets the Social Security Number (SSN) associated with an employee.
        /// </summary>
        public string SSN
        {
            get => _ssn;
            set => _ssn = value;
        }

        /// <summary>
        /// Gets or sets the first name of the employee.
        /// </summary>
        public string FirstName
        {
            get => _firstName;
            set => _firstName = value;
        }

        /// <summary>
        /// Gets or sets the employee's last name.
        /// </summary>
        public string LastName
        {
            get => _lastName;
            set => _lastName = value;
        }

        /// <summary>
        /// Gets or sets the employee's date of birth.
        /// </summary>
        public DateTime BirthDate
        {
            get => _birthDate;
            set 
            {
                // Domain validation: Just ensure it's a valid date (format validation done in business layer)
                _birthDate = value;
            }
        }

        /// <summary>
        /// Gets or sets the employee's contact phone number.
        /// </summary>
        public string Phone
        {
            get => _phone;
            set => _phone = value;
        }

        /// <summary>
        /// Gets or sets the employee's business email address.
        /// </summary>
        public string Email
        {
            get => _email;
            set => _email = value;
        }

        // Constructors
        public Employee() { }

        /// <summary>
        /// Parameterized constructor for Employee with basic identification information.
        /// </summary>
        /// <param name="ssn">Social Security Number - unique identifier</param>
        /// <param name="firstName">Employee's first name</param>
        /// <param name="lastName">Employee's last name</param>
        public Employee(string ssn, string firstName, string lastName)
        {
            SSN = ssn;
            FirstName = firstName;
            LastName = lastName;
        }

        /// <summary>
        /// Gets the full name of the employee by combining first and last names.
        /// </summary>
        /// <returns>Full name in "FirstName LastName" format</returns>
        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        /// <summary>
        /// Gets the type of employee (e.g., Salaried, Hourly).
        /// </summary>
        public virtual string GetEmployeeType()
        {
            return "Employee";
        }

        /// <summary>
        /// Calculates the total earnings for this employee.
        /// This is an abstract method that must be implemented by derived classes.
        /// </summary>
        /// <returns>The calculated total earnings as a double value.</returns>
        public abstract double CalculateEarnings();

        // Abstract methods

        /// <summary>
        /// Abstract method to display employee information.
        /// Must be implemented by derived classes to provide specific display formatting
        /// appropriate for each employee type (Salaried, Hourly, etc.).
        /// </summary>
        public abstract void Display();

        /// <summary>
        /// Returns a string representation of the employee with basic information.
        /// Provides a standardized format for logging and debugging purposes.
        /// </summary>
        /// <returns>Formatted string containing SSN, name, birth date, phone, and email</returns>
        public override string ToString()
        {
            return $"SSN: {SSN}, Name: {FirstName} {LastName}, BirthDate: {BirthDate:dd/MM/yyyy}, Phone: {Phone}, Email: {Email}";
        }
    }
}
