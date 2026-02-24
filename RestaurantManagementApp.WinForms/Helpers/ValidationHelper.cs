using System.Text.RegularExpressions;

namespace RestaurantManagementApp.WinForms.Helpers;

/// <summary>
/// Helper class for common validation operations
/// </summary>
public static class ValidationHelper
{
    /// <summary>
    /// Check if string is null or empty
    /// </summary>
    public static bool IsNullOrEmpty(string? value)
    {
        return string.IsNullOrWhiteSpace(value);
    }

    /// <summary>
    /// Validate required field
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateRequired(string? value, string fieldName)
    {
        if (IsNullOrEmpty(value))
        {
            return (false, $"{fieldName} không được để trống.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate string length
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateLength(string? value, string fieldName, int minLength, int maxLength)
    {
        if (IsNullOrEmpty(value))
        {
            return (false, $"{fieldName} không được để trống.");
        }

        if (value!.Length < minLength)
        {
            return (false, $"{fieldName} phải có ít nhất {minLength} ký tự.");
        }

        if (value.Length > maxLength)
        {
            return (false, $"{fieldName} không được vượt quá {maxLength} ký tự.");
        }

        return (true, string.Empty);
    }

    /// <summary>
    /// Validate numeric value
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateNumeric(string? value, string fieldName)
    {
        if (IsNullOrEmpty(value))
        {
            return (false, $"{fieldName} không được để trống.");
        }

        if (!decimal.TryParse(value, out _))
        {
            return (false, $"{fieldName} phải là số hợp lệ.");
        }

        return (true, string.Empty);
    }

    /// <summary>
    /// Validate numeric range
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateRange(decimal value, string fieldName, decimal min, decimal max)
    {
        if (value < min || value > max)
        {
            return (false, $"{fieldName} phải nằm trong khoảng từ {min} đến {max}.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate positive number
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidatePositive(decimal value, string fieldName)
    {
        if (value <= 0)
        {
            return (false, $"{fieldName} phải lớn hơn 0.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate email format
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateEmail(string? email)
    {
        if (IsNullOrEmpty(email))
        {
            return (false, "Email không được để trống.");
        }

        var emailRegex = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        if (!Regex.IsMatch(email!, emailRegex))
        {
            return (false, "Email không đúng định dạng.");
        }

        return (true, string.Empty);
    }

    /// <summary>
    /// Validate phone number (Vietnamese format)
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidatePhone(string? phone)
    {
        if (IsNullOrEmpty(phone))
        {
            return (false, "Số điện thoại không được để trống.");
        }

        // Vietnamese phone: 10-11 digits, starts with 0
        var phoneRegex = @"^0\d{9,10}$";
        if (!Regex.IsMatch(phone!, phoneRegex))
        {
            return (false, "Số điện thoại không đúng định dạng (10-11 số, bắt đầu bằng 0).");
        }

        return (true, string.Empty);
    }

    /// <summary>
    /// Validate date range
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateDateRange(DateTime? fromDate, DateTime? toDate)
    {
        if (fromDate.HasValue && toDate.HasValue && fromDate.Value > toDate.Value)
        {
            return (false, "Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate future date
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateFutureDate(DateTime date, string fieldName)
    {
        if (date <= DateTime.Now)
        {
            return (false, $"{fieldName} phải là ngày trong tương lai.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate past date
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidatePastDate(DateTime date, string fieldName)
    {
        if (date >= DateTime.Now)
        {
            return (false, $"{fieldName} phải là ngày trong quá khứ.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate ComboBox selection
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateComboBoxSelection(ComboBox comboBox, string fieldName)
    {
        if (comboBox.SelectedIndex == -1 || comboBox.SelectedItem == null)
        {
            return (false, $"Vui lòng chọn {fieldName}.");
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Validate DataGridView has rows
    /// </summary>
    public static (bool IsValid, string ErrorMessage) ValidateDataGridViewHasRows(DataGridView dataGridView, string message)
    {
        if (dataGridView.Rows.Count == 0)
        {
            return (false, message);
        }
        return (true, string.Empty);
    }

    /// <summary>
    /// Show validation errors
    /// </summary>
    public static void ShowValidationErrors(List<string> errors)
    {
        if (errors.Any())
        {
            var message = "Vui lòng kiểm tra các lỗi sau:\n\n" + string.Join("\n", errors.Select((e, i) => $"{i + 1}. {e}"));
            MessageHelper.ShowValidationError(message);
        }
    }
}
