using System;

namespace RestaurantManagement.ConsoleApp.Business.Validators
{
    /// <summary>
    /// Defines methods for validating various employee-related input fields.
    /// </summary>
    /// <remarks>This interface provides methods to validate common employee data fields such as phone
    /// numbers,  email addresses, birth dates, and numeric or string values. Each method attempts validation and 
    /// returns a boolean indicating success or failure, along with relevant output parameters for error  messages or
    /// parsed values.</remarks>
    internal interface IEmployeeValidator
    {
        bool TryValidatePhone(string phone, out string errorMessage);
        bool TryValidateEmail(string email, out string errorMessage);
        bool TryValidateBirthDate(string dateString, out DateTime birthDate, out string errorMessage);
        bool TryValidateDoubleValue(string input, double minValue, double maxValue, out double value, out string errorMessage);
        bool TryValidateRequiredString(string input, string fieldName, out string errorMessage);
    }
}
