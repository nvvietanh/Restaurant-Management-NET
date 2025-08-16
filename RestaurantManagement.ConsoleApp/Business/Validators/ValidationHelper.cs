using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace RestaurantManagement.ConsoleApp.Business.Validators
{
    /// <summary>
    /// Provides utility methods for validating and parsing user input, including required fields, numeric values, and
    /// date formats.
    /// </summary>
    internal static class ValidationHelper
    {

        /// <summary>
        /// Attempts to parse a birth date from the specified string input.
        /// </summary>
        /// <remarks>The input string must not be null, empty, or consist only of whitespace.
        /// <param name="dateString">The string representation of the birth date, expected in the format "dd/MM/yyyy".</param>
        /// <param name="birthDate">When this method returns, contains the parsed <see cref="DateTime"/> value if the parsing was successful; 
        /// otherwise, the default value of <see cref="DateTime"/>.</param>
        /// <param name="errorMessage">When this method returns, contains an error message describing why the parsing failed,  or <see
        /// langword="null"/> if the parsing was successful.</param>
        /// <returns><see langword="true"/> if the input string was successfully parsed into a valid birth date; otherwise, <see
        /// langword="false"/>.</returns>
        public static bool TryParseBirthDateInput(string dateString, out DateTime birthDate, out string errorMessage)
        {
            birthDate = default;
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(dateString))
            {
                errorMessage = "Birth date cannot be empty";
                return false;
            }

            // Input format parsing - try to parse the date
            if (!DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out birthDate))
            {
                errorMessage = "Birth date must be in dd/MM/yyyy format";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Attempts to validate a string input as a double within a specified range.
        /// </summary
        /// <param name="input">The string input to validate.</param>
        /// <param name="minValue">The minimum allowable value for the input.</param>
        /// <param name="maxValue">The maximum allowable value for the input.</param>
        /// <param name="value">When this method returns, contains the parsed double value if the validation succeeds; otherwise, 0.</param>
        /// <param name="errorMessage">When this method returns, contains an error message describing why the validation failed,  or <see
        /// langword="null"/> if the validation succeeds.</param>
        /// <returns><see langword="true"/> if the input is a valid double within the specified range; otherwise, <see
        /// langword="false"/>.</returns>
        public static bool TryValidateDoubleInput(string input, double minValue, double maxValue, out double value, out string errorMessage)
        {
            value = 0;
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = "Value cannot be empty";
                return false;
            }

            // Input parsing
            if (!double.TryParse(input, out value))
            {
                errorMessage = "Invalid number format";
                return false;
            }

            // Input range validation
            if (value < minValue)
            {
                errorMessage = $"Value cannot be less than {minValue}";
                return false;
            }

            if (value > maxValue)
            {
                errorMessage = $"Value cannot be greater than {maxValue}";
                return false;
            }

            return true;
        }

        /// <summary>
        /// Attempts to validate the specified text input and provides an error message if validation fails.
        /// </summary>
        /// <param name="input">The text input to validate. Must not be null, empty, or consist only of whitespace.</param>
        /// <param name="fieldName">The name of the field associated with the input, used in the error message if validation fails.</param>
        /// <param name="errorMessage">When this method returns, contains the error message describing why validation failed,  or <see
        /// langword="null"/> if validation succeeds.</param>
        /// <returns><see langword="true"/> if the input is valid; otherwise, <see langword="false"/>.</returns>
        public static bool TryValidateTextInput(string input, string fieldName, out string errorMessage)
        {
            errorMessage = null;
            
            if (string.IsNullOrWhiteSpace(input))
            {
                errorMessage = $"{fieldName} cannot be empty";
                return false;
            }

            string trimmed = input.Trim();

            return true;
        }
    }
}
