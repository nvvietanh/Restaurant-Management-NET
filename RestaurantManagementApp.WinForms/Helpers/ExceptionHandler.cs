namespace RestaurantManagementApp.WinForms.Helpers;

/// <summary>
/// Global exception handler for the application
/// </summary>
public static class ExceptionHandler
{
    /// <summary>
    /// Initialize global exception handlers
    /// </summary>
    public static void Initialize()
    {
        // Handle unhandled exceptions in UI thread
        System.Windows.Forms.Application.ThreadException += Application_ThreadException;

        // Handle unhandled exceptions in non-UI threads
        AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

        // Handle unhandled exceptions in async/await
        TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
    }

    private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
    {
        LogException(e.Exception);
        ShowErrorDialog(e.Exception);
    }

    private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            LogException(ex);
            ShowErrorDialog(ex);
        }
    }

    private static void TaskScheduler_UnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        LogException(e.Exception);
        e.SetObserved(); // Prevent app from crashing
    }

    /// <summary>
    /// Log exception (can be extended to log to file or external service)
    /// </summary>
    private static void LogException(Exception ex)
    {
        try
        {
            // TODO: Implement proper logging (e.g., to file, database, or logging service)
            var logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] ERROR: {ex.Message}\n" +
                           $"Stack Trace: {ex.StackTrace}\n" +
                           $"Inner Exception: {ex.InnerException?.Message}\n\n";

            var logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            Directory.CreateDirectory(logPath);
            
            var logFile = Path.Combine(logPath, $"error_{DateTime.Now:yyyyMMdd}.log");
            File.AppendAllText(logFile, logMessage);
        }
        catch
        {
            // Ignore logging errors
        }
    }

    /// <summary>
    /// Show error dialog to user
    /// </summary>
    private static void ShowErrorDialog(Exception ex)
    {
        var message = GetUserFriendlyMessage(ex);
        MessageBox.Show(
            message,
            "Lỗi hệ thống",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error
        );
    }

    /// <summary>
    /// Get user-friendly error message
    /// </summary>
    private static string GetUserFriendlyMessage(Exception ex)
    {
        return ex switch
        {
            UnauthorizedAccessException => "Bạn không có quyền thực hiện thao tác này.",
            InvalidOperationException => "Thao tác không hợp lệ. Vui lòng thử lại.",
            ArgumentException => "Dữ liệu đầu vào không hợp lệ.",
            TimeoutException => "Thao tác quá thời gian chờ. Vui lòng kiểm tra kết nối.",
            HttpRequestException => "Không thể kết nối đến máy chủ. Vui lòng kiểm tra kết nối mạng.",
            // Gộp xử lý cả hai loại SqlException do chúng có thể không luôn được tham chiếu cùng lúc:
            _ when ex.GetType().FullName == "System.Data.SqlClient.SqlException" || ex.GetType().FullName == "Microsoft.Data.SqlClient.SqlException"
                => "Lỗi kết nối cơ sở dữ liệu. Vui lòng liên hệ quản trị viên.",
            _ => $"Đã xảy ra lỗi: {ex.Message}\n\nVui lòng liên hệ bộ phận hỗ trợ nếu lỗi tiếp tục xảy ra."
        };
    }

    /// <summary>
    /// Handle exception with custom action
    /// </summary>
    public static void Handle(Exception ex, Action<Exception>? customAction = null)
    {
        LogException(ex);
        
        if (customAction != null)
        {
            customAction(ex);
        }
        else
        {
            ShowErrorDialog(ex);
        }
    }

    /// <summary>
    /// Execute action with exception handling
    /// </summary>
    public static void Execute(Action action, string? errorMessage = null)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            LogException(ex);
            MessageHelper.ShowError(errorMessage ?? GetUserFriendlyMessage(ex));
        }
    }

    /// <summary>
    /// Execute async action with exception handling
    /// </summary>
    public static async Task ExecuteAsync(Func<Task> action, string? errorMessage = null)
    {
        try
        {
            await action();
        }
        catch (Exception ex)
        {
            LogException(ex);
            MessageHelper.ShowError(errorMessage ?? GetUserFriendlyMessage(ex));
        }
    }

    /// <summary>
    /// Execute function with exception handling and return value
    /// </summary>
    public static T? Execute<T>(Func<T> func, string? errorMessage = null)
    {
        try
        {
            return func();
        }
        catch (Exception ex)
        {
            LogException(ex);
            MessageHelper.ShowError(errorMessage ?? GetUserFriendlyMessage(ex));
            return default;
        }
    }

    /// <summary>
    /// Execute async function with exception handling and return value
    /// </summary>
    public static async Task<T?> ExecuteAsync<T>(Func<Task<T>> func, string? errorMessage = null)
    {
        try
        {
            return await func();
        }
        catch (Exception ex)
        {
            LogException(ex);
            MessageHelper.ShowError(errorMessage ?? GetUserFriendlyMessage(ex));
            return default;
        }
    }
}
