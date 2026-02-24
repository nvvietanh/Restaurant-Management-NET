using System.ComponentModel;

namespace RestaurantManagementApp.WinForms.Helpers;

/// <summary>
/// Helper class for data binding operations
/// </summary>
public static class DataBindingHelper
{
    /// <summary>
    /// Bind a list to a ComboBox
    /// </summary>
    public static void BindComboBox<T>(ComboBox comboBox, IEnumerable<T> data, string displayMember, string valueMember)
    {
        comboBox.DataSource = new BindingList<T>(data.ToList());
        comboBox.DisplayMember = displayMember;
        comboBox.ValueMember = valueMember;
    }

    /// <summary>
    /// Bind a list to a ComboBox with a default "Select" item
    /// </summary>
    public static void BindComboBoxWithDefault<T>(ComboBox comboBox, IEnumerable<T> data, string displayMember, string valueMember, string defaultText = "-- Chọn --")
    {
        var list = data.ToList();
        comboBox.DataSource = list;
        comboBox.DisplayMember = displayMember;
        comboBox.ValueMember = valueMember;
        
        if (list.Any())
        {
            comboBox.SelectedIndex = -1;
            comboBox.Text = defaultText;
        }
    }

    /// <summary>
    /// Bind a list to a ListBox
    /// </summary>
    public static void BindListBox<T>(ListBox listBox, IEnumerable<T> data, string displayMember)
    {
        listBox.DataSource = new BindingList<T>(data.ToList());
        listBox.DisplayMember = displayMember;
    }

    /// <summary>
    /// Bind a list to a CheckedListBox
    /// </summary>
    public static void BindCheckedListBox<T>(CheckedListBox checkedListBox, IEnumerable<T> data, string displayMember)
    {
        checkedListBox.DataSource = new BindingList<T>(data.ToList());
        checkedListBox.DisplayMember = displayMember;
    }

    /// <summary>
    /// Get selected items from CheckedListBox
    /// </summary>
    public static List<T> GetCheckedItems<T>(CheckedListBox checkedListBox)
    {
        var items = new List<T>();
        foreach (var item in checkedListBox.CheckedItems)
        {
            if (item is T typedItem)
            {
                items.Add(typedItem);
            }
        }
        return items;
    }

    /// <summary>
    /// Set checked items in CheckedListBox
    /// </summary>
    public static void SetCheckedItems<T>(CheckedListBox checkedListBox, IEnumerable<T> itemsToCheck, Func<T, T, bool> comparer)
    {
        for (int i = 0; i < checkedListBox.Items.Count; i++)
        {
            if (checkedListBox.Items[i] is T item)
            {
                bool shouldCheck = itemsToCheck.Any(x => comparer(x, item));
                checkedListBox.SetItemChecked(i, shouldCheck);
            }
        }
    }

    /// <summary>
    /// Bind data to DataGridView
    /// </summary>
    public static void BindDataGridView<T>(DataGridView dataGridView, IEnumerable<T> data)
    {
        dataGridView.DataSource = new BindingList<T>(data.ToList());
    }

    /// <summary>
    /// Get selected row data from DataGridView
    /// </summary>
    public static T? GetSelectedRow<T>(DataGridView dataGridView) where T : class
    {
        if (dataGridView.SelectedRows.Count > 0)
        {
            return dataGridView.SelectedRows[0].DataBoundItem as T;
        }
        return null;
    }

    /// <summary>
    /// Get all rows data from DataGridView
    /// </summary>
    public static List<T> GetAllRows<T>(DataGridView dataGridView) where T : class
    {
        var items = new List<T>();
        foreach (DataGridViewRow row in dataGridView.Rows)
        {
            if (row.DataBoundItem is T item)
            {
                items.Add(item);
            }
        }
        return items;
    }

    /// <summary>
    /// Clear ComboBox selection
    /// </summary>
    public static void ClearComboBox(ComboBox comboBox)
    {
        comboBox.SelectedIndex = -1;
    }

    /// <summary>
    /// Set ComboBox selected value safely
    /// </summary>
    public static void SetComboBoxValue(ComboBox comboBox, object? value)
    {
        if (value == null)
        {
            comboBox.SelectedIndex = -1;
            return;
        }

        comboBox.SelectedValue = value;
    }

    /// <summary>
    /// Format currency for display
    /// </summary>
    public static string FormatCurrency(decimal value, string currency = "VND")
    {
        if (currency == "VND")
        {
            return value.ToString("#,##0") + " ₫";
        }
        return value.ToString("C");
    }

    /// <summary>
    /// Format date for display
    /// </summary>
    public static string FormatDate(DateTime? date, string format = "dd/MM/yyyy")
    {
        return date?.ToString(format) ?? string.Empty;
    }

    /// <summary>
    /// Format datetime for display
    /// </summary>
    public static string FormatDateTime(DateTime? dateTime, string format = "dd/MM/yyyy HH:mm")
    {
        return dateTime?.ToString(format) ?? string.Empty;
    }
}
