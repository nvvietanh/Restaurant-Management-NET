namespace RestaurantManagementApp.WinForms.Helpers;

/// <summary>
/// Helper class for displaying standardized message boxes
/// </summary>
public static class MessageHelper
{
    /// <summary>
    /// Show success message
    /// </summary>
    public static void ShowSuccess(string message, string title = "Thành công")
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Show error message
    /// </summary>
    public static void ShowError(string message, string title = "Lỗi")
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Show warning message
    /// </summary>
    public static void ShowWarning(string message, string title = "Cảnh báo")
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>
    /// Show information message
    /// </summary>
    public static void ShowInfo(string message, string title = "Thông tin")
    {
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>
    /// Show confirmation dialog
    /// </summary>
    public static bool ShowConfirmation(string message, string title = "Xác nhận")
    {
        var result = MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        return result == DialogResult.Yes;
    }

    /// <summary>
    /// Show Yes/No/Cancel dialog
    /// </summary>
    public static DialogResult ShowYesNoCancel(string message, string title = "Xác nhận")
    {
        return MessageBox.Show(message, title, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
    }

    /// <summary>
    /// Show exception message
    /// </summary>
    public static void ShowException(Exception ex, string title = "Lỗi hệ thống")
    {
        var message = $"Đã xảy ra lỗi: {ex.Message}\n\nChi tiết: {ex.InnerException?.Message ?? "Không có"}";
        MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>
    /// Show validation error
    /// </summary>
    public static void ShowValidationError(string message)
    {
        ShowError(message, "Lỗi dữ liệu");
    }

    /// <summary>
    /// Show delete confirmation
    /// </summary>
    public static bool ConfirmDelete(string itemName)
    {
        return ShowConfirmation($"Bạn có chắc chắn muốn xóa '{itemName}' không?\n\nHành động này không thể hoàn tác.", "Xác nhận xóa");
    }

    /// <summary>
    /// Show save confirmation
    /// </summary>
    public static bool ConfirmSave()
    {
        return ShowConfirmation("Bạn có muốn lưu các thay đổi không?", "Xác nhận lưu");
    }

    /// <summary>
    /// Show unsaved changes warning
    /// </summary>
    public static DialogResult ShowUnsavedChanges()
    {
        return ShowYesNoCancel(
            "Có thay đổi chưa được lưu. Bạn có muốn lưu trước khi đóng không?",
            "Thay đổi chưa lưu"
        );
    }
}
