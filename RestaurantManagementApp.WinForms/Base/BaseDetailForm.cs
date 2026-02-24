using RestaurantManagementApp.WinForms.Helpers;

namespace RestaurantManagementApp.WinForms.Base;

/// <summary>
/// Base form for detail/edit views with validation and save/cancel operations
/// </summary>
public abstract class BaseDetailForm : BaseForm
{
    protected Button? SaveButton { get; set; }
    protected Button? CancelButton { get; set; }
    
    protected bool IsEditMode { get; set; }
    protected Guid? EditingId { get; set; }

    public BaseDetailForm()
    {
        InitializeDetailComponents();
    }

    private void InitializeDetailComponents()
    {
        // Set form properties for dialog
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(600, 400);
    }

    /// <summary>
    /// Setup save and cancel buttons
    /// </summary>
    protected void SetupButtons(Button save, Button cancel)
    {
        SaveButton = save;
        CancelButton = cancel;

        SaveButton.Click += async (s, e) => await SaveButton_Click();
        CancelButton.Click += CancelButton_Click;

        // Set as accept/cancel buttons
        AcceptButton = SaveButton;
        CancelButton.DialogResult = DialogResult.Cancel;
    }

    /// <summary>
    /// Set form to edit mode
    /// </summary>
    protected virtual void SetEditMode(Guid id)
    {
        IsEditMode = true;
        EditingId = id;
        Text = Text.Replace("Thêm", "Chỉnh sửa");
    }

    /// <summary>
    /// Set form to add mode
    /// </summary>
    protected virtual void SetAddMode()
    {
        IsEditMode = false;
        EditingId = null;
    }

    /// <summary>
    /// Validate form - must be implemented by derived classes
    /// </summary>
    protected abstract bool ValidateForm();

    /// <summary>
    /// Save data - must be implemented by derived classes
    /// </summary>
    protected abstract Task<bool> SaveDataAsync();

    /// <summary>
    /// Load data for edit mode - must be implemented by derived classes
    /// </summary>
    protected abstract Task LoadDataAsync(Guid id);

    /// <summary>
    /// Handle save button click
    /// </summary>
    private async Task SaveButton_Click()
    {
        if (!ValidateForm())
        {
            return;
        }

        var success = await ExecuteAsync(async () =>
        {
            var result = await SaveDataAsync();
            if (result)
            {
                MessageHelper.ShowSuccess(
                    IsEditMode ? "Cập nhật thành công!" : "Thêm mới thành công!"
                );
                MarkAsClean();
                DialogResult = DialogResult.OK;
                Close();
            }
            return result;
        }, "Lỗi khi lưu dữ liệu");
    }

    /// <summary>
    /// Handle cancel button click
    /// </summary>
    private void CancelButton_Click(object? sender, EventArgs e)
    {
        if (IsDirty)
        {
            var result = MessageHelper.ShowConfirmation(
                "Bạn có chắc chắn muốn hủy? Các thay đổi sẽ không được lưu.",
                "Xác nhận hủy"
            );

            if (!result)
            {
                return;
            }
        }

        DialogResult = DialogResult.Cancel;
        Close();
    }

    /// <summary>
    /// Clear all input controls
    /// </summary>
    protected void ClearForm()
    {
        foreach (Control control in Controls)
        {
            ClearControl(control);
        }
        MarkAsClean();
    }

    /// <summary>
    /// Recursively clear controls
    /// </summary>
    private void ClearControl(Control control)
    {
        if (control is TextBox textBox)
        {
            textBox.Clear();
        }
        else if (control is ComboBox comboBox)
        {
            comboBox.SelectedIndex = -1;
        }
        else if (control is CheckBox checkBox)
        {
            checkBox.Checked = false;
        }
        else if (control is NumericUpDown numericUpDown)
        {
            numericUpDown.Value = numericUpDown.Minimum;
        }
        else if (control is DateTimePicker dateTimePicker)
        {
            dateTimePicker.Value = DateTime.Now;
        }
        else if (control is CheckedListBox checkedListBox)
        {
            for (int i = 0; i < checkedListBox.Items.Count; i++)
            {
                checkedListBox.SetItemChecked(i, false);
            }
        }
        else if (control.HasChildren)
        {
            foreach (Control child in control.Controls)
            {
                ClearControl(child);
            }
        }
    }

    /// <summary>
    /// Enable/disable all input controls
    /// </summary>
    protected void SetControlsEnabled(bool enabled)
    {
        foreach (Control control in Controls)
        {
            if (control != SaveButton && control != CancelButton)
            {
                SetControlEnabled(control, enabled);
            }
        }
    }

    /// <summary>
    /// Recursively enable/disable controls
    /// </summary>
    private void SetControlEnabled(Control control, bool enabled)
    {
        if (control is TextBox || control is ComboBox || control is CheckBox || 
            control is NumericUpDown || control is DateTimePicker || control is CheckedListBox)
        {
            control.Enabled = enabled;
        }
        else if (control.HasChildren)
        {
            foreach (Control child in control.Controls)
            {
                SetControlEnabled(child, enabled);
            }
        }
    }

    /// <summary>
    /// Collect validation errors from multiple fields
    /// </summary>
    protected List<string> CollectValidationErrors(params (bool IsValid, string ErrorMessage)[] validations)
    {
        var errors = new List<string>();
        
        foreach (var validation in validations)
        {
            if (!validation.IsValid)
            {
                errors.Add(validation.ErrorMessage);
            }
        }

        return errors;
    }

    /// <summary>
    /// Show validation errors if any
    /// </summary>
    protected bool ShowValidationErrorsIfAny(List<string> errors)
    {
        if (errors.Any())
        {
            ValidationHelper.ShowValidationErrors(errors);
            return false;
        }
        return true;
    }
}
