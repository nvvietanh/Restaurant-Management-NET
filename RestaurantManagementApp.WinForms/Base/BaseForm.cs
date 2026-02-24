using RestaurantManagementApp.WinForms.Helpers;

namespace RestaurantManagementApp.WinForms.Base;

/// <summary>
/// Base form class with common functionality for all forms
/// </summary>
public class BaseForm : Form
{
    protected bool IsDirty { get; set; }
    protected bool IsLoading { get; set; }

    public BaseForm()
    {
        InitializeBaseComponents();
    }

    private void InitializeBaseComponents()
    {
        // Set default form properties
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9F);
        
        // Handle form closing with dirty check
        FormClosing += BaseForm_FormClosing;
    }

    private void BaseForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (IsDirty && e.CloseReason == CloseReason.UserClosing)
        {
            var result = MessageHelper.ShowUnsavedChanges();
            
            if (result == DialogResult.Yes)
            {
                // Try to save
                if (!SaveChanges())
                {
                    e.Cancel = true; // Cancel closing if save failed
                }
            }
            else if (result == DialogResult.Cancel)
            {
                e.Cancel = true; // Cancel closing
            }
            // If No, continue closing without saving
        }
    }

    /// <summary>
    /// Override this method to implement save logic
    /// </summary>
    protected virtual bool SaveChanges()
    {
        return true;
    }

    /// <summary>
    /// Show loading indicator
    /// </summary>
    protected virtual void ShowLoading()
    {
        IsLoading = true;
        Cursor = Cursors.WaitCursor;
        Enabled = false;
    }

    /// <summary>
    /// Hide loading indicator
    /// </summary>
    protected virtual void HideLoading()
    {
        IsLoading = false;
        Cursor = Cursors.Default;
        Enabled = true;
    }

    /// <summary>
    /// Execute async operation with loading indicator and error handling
    /// </summary>
    protected async Task ExecuteAsync(Func<Task> action, string? errorMessage = null)
    {
        try
        {
            ShowLoading();
            await action();
        }
        catch (Exception ex)
        {
            HandleException(ex, errorMessage);
        }
        finally
        {
            HideLoading();
        }
    }

    /// <summary>
    /// Execute async operation with loading indicator, error handling, and return value
    /// </summary>
    protected async Task<T?> ExecuteAsync<T>(Func<Task<T>> action, string? errorMessage = null)
    {
        try
        {
            ShowLoading();
            return await action();
        }
        catch (Exception ex)
        {
            HandleException(ex, errorMessage);
            return default;
        }
        finally
        {
            HideLoading();
        }
    }

    /// <summary>
    /// Handle exceptions with logging and user notification
    /// </summary>
    protected virtual void HandleException(Exception ex, string? customMessage = null)
    {
        // TODO: Add logging here
        var message = customMessage ?? "Đã xảy ra lỗi khi thực hiện thao tác.";
        MessageHelper.ShowException(ex, message);
    }

    /// <summary>
    /// Mark form as dirty (has unsaved changes)
    /// </summary>
    protected void MarkAsDirty()
    {
        IsDirty = true;
    }

    /// <summary>
    /// Mark form as clean (no unsaved changes)
    /// </summary>
    protected void MarkAsClean()
    {
        IsDirty = false;
    }

    /// <summary>
    /// Setup text changed event for controls to mark form as dirty
    /// </summary>
    protected void SetupDirtyTracking(params Control[] controls)
    {
        foreach (var control in controls)
        {
            if (control is TextBox textBox)
            {
                textBox.TextChanged += (s, e) => MarkAsDirty();
            }
            else if (control is ComboBox comboBox)
            {
                comboBox.SelectedIndexChanged += (s, e) => MarkAsDirty();
            }
            else if (control is CheckBox checkBox)
            {
                checkBox.CheckedChanged += (s, e) => MarkAsDirty();
            }
            else if (control is NumericUpDown numericUpDown)
            {
                numericUpDown.ValueChanged += (s, e) => MarkAsDirty();
            }
            else if (control is DateTimePicker dateTimePicker)
            {
                dateTimePicker.ValueChanged += (s, e) => MarkAsDirty();
            }
        }
    }
}
