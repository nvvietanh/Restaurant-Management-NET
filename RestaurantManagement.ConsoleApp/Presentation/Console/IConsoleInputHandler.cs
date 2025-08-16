using System;

namespace RestaurantManagement.ConsoleApp.Presentation.Console
{
    /// <summary>
    /// Defines methods for handling console input and user interaction, including input validation, menu selection, and
    /// message display.
    /// </summary>
    internal interface IConsoleInputHandler
    {
        // Input validation methods
        string GetValidInput(string prompt, string fieldName);
        DateTime GetValidBirthDate();
        string GetValidPhone();
        string GetValidEmail();
        double GetValidDouble(string prompt, double minValue = 0, double maxValue = double.MaxValue);
        
        // Menu and general input methods
        string GetMenuChoice(string prompt);
        
        // User interaction methods
        void DisplayMessage(string message);
        void DisplayError(string errorMessage);
        void WaitForKeyPress();
    }
}
