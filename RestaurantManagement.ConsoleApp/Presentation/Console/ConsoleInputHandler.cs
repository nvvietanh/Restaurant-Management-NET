using RestaurantManagement.ConsoleApp.Business.Validators;
using System;

namespace RestaurantManagement.ConsoleApp.Presentation.Console
{
    /// <summary>
    /// Provides methods for handling console input and output operations, including validation of user input.
    /// </summary>
    internal class ConsoleInputHandler : IConsoleInputHandler
    {
        private IEmployeeValidator? _validator;

        public ConsoleInputHandler()
        {
            // Empty constructor for when validator is not needed
            // set input in utf-8 encoding
            System.Console.InputEncoding = System.Text.Encoding.UTF8;
        }

        public ConsoleInputHandler(IEmployeeValidator validator)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }
        
        // Method to set validator after construction
        public void SetEmployeeValidator(IEmployeeValidator validator)
        {
            _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        /// <summary>
        /// Prompts the user for input and validates it as a required string.
        /// </summary>
        /// <param name="prompt">The message displayed to the user to request input.</param>
        /// <param name="fieldName">The name of the field being validated, used in error messages.</param>
        /// <returns>The validated, non-empty input string entered by the user.</returns>
        public string GetValidInput(string prompt, string fieldName)
        {
            // Basic validation if no validator is provided
            if (_validator == null)
            {
                string input;
                do
                {
                    System.Console.Write(prompt);
                    input = System.Console.ReadLine()?.Trim() ?? string.Empty;
                    
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        System.Console.WriteLine($"Error: {fieldName} is required.");
                    }
                } while (string.IsNullOrWhiteSpace(input));
                
                return input;
            }
            
            // Validation with employee validator
            string validInput;
            while (true)
            {
                System.Console.Write(prompt);
                validInput = System.Console.ReadLine()?.Trim() ?? string.Empty;

                // Validate the input using the validator
                if (_validator.TryValidateRequiredString(validInput, fieldName, out string errorMessage))
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine($"Error: {errorMessage}");
                }
            }
            return validInput;
        }

        /// <summary>
        /// Prompts the user to enter a valid birth date and returns the parsed <see cref="DateTime"/> value.
        /// </summary>
        /// <returns>A <see cref="DateTime"/> representing the valid birth date entered by the user.</returns>
        public DateTime GetValidBirthDate()
        {
            if (_validator == null)
                throw new InvalidOperationException("Employee validator is required for this operation.");
                
            DateTime birthDate;

            // Loop until a valid birth date is provided
            while (true)
            {
                System.Console.Write("Enter Birth Date (dd/MM/yyyy): ");
                string birthDateStr = System.Console.ReadLine()?.Trim() ?? string.Empty;
                
                if (_validator.TryValidateBirthDate(birthDateStr, out birthDate, out string errorMessage))
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine($"Error: {errorMessage}");
                }
            }
            return birthDate;
        }

        /// <summary>
        /// Prompts the user to enter a phone number and validates the input.
        /// </summary>
        /// <returns>A valid phone number entered by the user as a trimmed string.</returns>
        public string GetValidPhone()
        {
            if (_validator == null)
                throw new InvalidOperationException("Employee validator is required for this operation.");
                
            string phone;

            // Loop until a valid phone number is provided
            while (true)
            {
                System.Console.Write("Enter Phone: ");
                phone = System.Console.ReadLine()?.Trim() ?? string.Empty;
                
                if (_validator.TryValidatePhone(phone, out string errorMessage))
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine($"Error: {errorMessage}");
                }
            }
            return phone;
        }

        /// <summary>
        /// Prompts the user to enter an email address and validates the input.
        /// </summary>
        /// <returns>A valid email address entered by the user.</returns>
        public string GetValidEmail()
        {
            if (_validator == null)
                throw new InvalidOperationException("Employee validator is required for this operation.");
                
            string email;
            while (true)
            {
                System.Console.Write("Enter Email: ");
                email = System.Console.ReadLine()?.Trim() ?? string.Empty;
                
                if (_validator.TryValidateEmail(email, out string errorMessage))
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine($"Error: {errorMessage}");
                }
            }
            return email;
        }

        public double GetValidDouble(string prompt, double minValue = double.MinValue, double maxValue = double.MaxValue)
        {
            if (_validator == null)
            {
                double value;
                while (true)
                {
                    System.Console.Write(prompt);
                    string input = System.Console.ReadLine()?.Trim() ?? string.Empty;
                    
                    if (double.TryParse(input, out value))
                    {
                        if (value >= minValue && value <= maxValue)
                        {
                            break;
                        }
                        else
                        {
                            System.Console.WriteLine($"Error: Value must be between {minValue} and {maxValue}.");
                        }
                    }
                    else
                    {
                        System.Console.WriteLine("Error: Please enter a valid number.");
                    }
                }
                return value;
            }
            
            // Validation with employee validator
            double validValue;
            while (true)
            {
                System.Console.Write(prompt);
                string? input = System.Console.ReadLine()?.Trim();
                
                if (_validator.TryValidateDoubleValue(input, minValue, maxValue, out validValue, out string errorMessage))
                {
                    break;
                }
                else
                {
                    System.Console.WriteLine($"Error: {errorMessage}");
                }
            }
            return validValue;
        }

        /// <summary>
        /// Displays a prompt to the user and retrieves their input.
        /// </summary>
        /// <param name="prompt">The message to display to the user before reading input.</param>
        /// <returns>The user's input as a trimmed string, or empty string if no input was provided.</returns>
        public string GetMenuChoice(string prompt)
        {
            System.Console.Write(prompt);
            return System.Console.ReadLine()?.Trim() ?? string.Empty;
        }

        public void DisplayMessage(string message)
        {
            System.Console.WriteLine(message);
        }

        public void DisplayError(string errorMessage)
        {
            System.Console.WriteLine($"Error: {errorMessage}");
        }

        public void WaitForKeyPress()
        {
            System.Console.WriteLine("\nPress any key to continue...");
            System.Console.ReadKey();
        }
    }
}
