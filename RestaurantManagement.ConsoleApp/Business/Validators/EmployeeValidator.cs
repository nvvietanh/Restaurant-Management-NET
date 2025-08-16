using System;

namespace RestaurantManagement.ConsoleApp.Business.Validators
{
    /// <summary>
    /// Business layer validator for employee input processing
    /// </summary>
    internal class EmployeeValidator : IEmployeeValidator
    {
        /// <summary>
        /// Attempts to validate the specified phone number and provides an error message if validation fails.
        /// </summary>
        /// <param name="phone">The phone number to validate. Can include non-digit characters such as spaces or dashes.</param>
        /// <param name="errorMessage">When this method returns, contains an error message describing why the validation failed,
        /// or an empty string if the validation succeeds. This parameter is passed uninitialized.</param>
        /// <returns><see langword="true"/> if the phone number is valid; otherwise, <see langword="false"/>.</returns>
        public bool TryValidatePhone(string phone, out string errorMessage)
        {
            // Check if the phone number is null, empty, or consists only of whitespace
            if (string.IsNullOrWhiteSpace(phone))
            {
                errorMessage = "Phone is required.";
                return false;
            }

            // Remove non-digit characters and check the length
            string digits = System.Text.RegularExpressions.Regex.Replace(phone, @"[^\d]", "");

            // Check if the phone number contains at least 7 digits
            if (digits.Length < 7)
            {
                errorMessage = "Phone must contain at least 7 digits for valid contact.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Attempts to validate the specified email address and provides an error message if validation fails.
        /// </summary>
        /// <param name="email">The email address to validate. Cannot be null, empty, or consist only of whitespace.</param>
        /// <param name="errorMessage">When this method returns, contains an error message describing why the validation failed, 
        /// or an empty string if the email address is valid. This parameter is passed uninitialized.</param>
        /// <returns><see langword="true"/> if the email address is valid; otherwise, <see langword="false"/>.</returns>
        public bool TryValidateEmail(string email, out string errorMessage)
        {
            // Check if the email is null, empty, or consists only of whitespace
            if (string.IsNullOrWhiteSpace(email))
            {
                errorMessage = "Email is required.";
                return false;
            }

            // Check if the email contains '@' and a domain
            var parts = email.Split('@');
            if (parts.Length != 2)
            {
                errorMessage = "Email must contain '@' and a domain.";
                return false;
            }

            string local = parts[0];
            string domain = parts[1];

            // Validate local part
            if (local.Length == 0 || local.Length > 64)
            {
                errorMessage = "Email local part must be 1-64 characters.";
                return false;
            }
            if (local.StartsWith('.') || local.EndsWith('.') || local.Contains(".."))
            {
                errorMessage = "Email local part cannot start/end with '.' or contain consecutive dots.";
                return false;
            }
            foreach (char c in local)
            {
                if (!(char.IsLetterOrDigit(c) || "!#$%&'*+-/=?^_{|}~".Contains(c) || c == '.'))
                {
                    errorMessage = "Email local part contains invalid characters.";
                    return false;
                }
            }

            // Validate domain part
            if (domain.Length == 0 || domain.Length > 255)
            {
                errorMessage = "Email domain part must be 1-255 characters.";
                return false;
            }
            if (!domain.Contains('.'))
            {
                errorMessage = "Email domain must contain a dot ('.').";
                return false;
            }
            var domainLabels = domain.Split('.');

            // Validate top-level domain (TLD)
            string tld = domainLabels[^1];
            if (tld.Length < 2 || tld.All(char.IsDigit))
            {
                errorMessage = "Email TLD must be at least 2 characters and not all digits.";
                return false;
            }
            errorMessage = string.Empty;
            return true;
        }

        /// <summary>
        /// Attempts to validate and parse a birth date from the specified input string.
        /// </summary>
        /// <param name="dateString">The input string representing the birth date to validate and parse.</param>
        /// <param name="birthDate">When this method returns, contains the parsed <see cref="DateTime"/> value if the validation succeeds; 
        /// otherwise, <see cref="DateTime.MinValue"/>.</param>
        /// <param name="errorMessage">When this method returns, contains an error message describing why the validation failed,
        /// or an empty string if the validation succeeds.</param>
        /// <returns><see langword="true"/> if the input string is successfully validated and parsed as a birth date;  otherwise,
        /// <see langword="false"/>.</returns>
        public bool TryValidateBirthDate(string dateString, out DateTime birthDate, out string errorMessage)
        {
            return ValidationHelper.TryParseBirthDateInput(dateString, out birthDate, out errorMessage);
        }

        /// <summary>
        /// Attempts to validate a string input as a double within a specified range.
        /// </summary>
        /// <param name="input">The string input to validate as a double.</param>
        /// <param name="minValue">The minimum allowable value for the double. Must be less than or equal to <paramref name="maxValue"/>.</param>
        /// <param name="maxValue">The maximum allowable value for the double. Must be greater than or equal to <paramref name="minValue"/>.</param>
        /// <param name="value">When this method returns, contains the parsed double value if validation succeeds; otherwise, contains 0.</param>
        /// <param name="errorMessage">When this method returns, contains an error message describing why validation failed, or an empty string if
        /// validation succeeds.</param>
        /// <returns><see langword="true"/> if the input is successfully validated as a double within the specified range;
        /// otherwise, <see langword="false"/>.</returns>
        public bool TryValidateDoubleValue(string input, double minValue, double maxValue, out double value, out string errorMessage)
        {
            return ValidationHelper.TryValidateDoubleInput(input, minValue, maxValue, out value, out errorMessage);
        }

        /// <summary>
        /// Attempts to validate that the specified string input is not null, empty, or whitespace.
        /// </summary>
        /// <param name="input">The string to validate.</param>
        /// <param name="fieldName">The name of the field being validated, used in the error message if validation fails.</param>
        /// <param name="errorMessage">When this method returns, contains the error message describing the validation failure, or <see
        /// langword="null"/> if the validation succeeds.</param>
        /// <returns><see langword="true"/> if the input is valid; otherwise, <see langword="false"/>.</returns>
        public bool TryValidateRequiredString(string input, string fieldName, out string errorMessage)
        {
            return ValidationHelper.TryValidateTextInput(input, fieldName, out errorMessage);
        }
    }
}
