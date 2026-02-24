using RestaurantManagementApp.WinForms.Helpers;

namespace RestaurantManagementApp.WinForms.Base;

/// <summary>
/// Base form for list/grid views with common CRUD operations
/// </summary>
public abstract class BaseListForm : BaseForm
{
    protected DataGridView DataGridView { get; set; } = null!;
    protected TextBox? SearchTextBox { get; set; }
    protected Button? AddButton { get; set; }
    protected Button? EditButton { get; set; }
    protected Button? DeleteButton { get; set; }
    protected Button? RefreshButton { get; set; }

    // Pagination
    protected int CurrentPage { get; set; } = 1;
    protected int PageSize { get; set; } = 20;
    protected int TotalRecords { get; set; }
    protected int TotalPages => (int)Math.Ceiling((double)TotalRecords / PageSize);

    public BaseListForm()
    {
        InitializeListComponents();
    }

    private void InitializeListComponents()
    {
        // Set form size
        Size = new Size(1000, 600);
        MinimumSize = new Size(800, 500);
    }

    /// <summary>
    /// Setup DataGridView with common settings
    /// </summary>
    protected void SetupDataGridView(DataGridView dgv)
    {
        DataGridView = dgv;
        
        // Common DataGridView settings
        DataGridView.AllowUserToAddRows = false;
        DataGridView.AllowUserToDeleteRows = false;
        DataGridView.ReadOnly = true;
        DataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        DataGridView.MultiSelect = false;
        DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        DataGridView.RowHeadersVisible = false;
        DataGridView.BackgroundColor = Color.White;
        DataGridView.BorderStyle = BorderStyle.Fixed3D;
        
        // Events
        DataGridView.CellDoubleClick += DataGridView_CellDoubleClick;
        DataGridView.SelectionChanged += DataGridView_SelectionChanged;
    }

    /// <summary>
    /// Setup common buttons
    /// </summary>
    protected void SetupButtons(Button? add = null, Button? edit = null, Button? delete = null, Button? refresh = null)
    {
        if (add != null)
        {
            AddButton = add;
            AddButton.Click += async (s, e) => await AddButton_Click();
        }

        if (edit != null)
        {
            EditButton = edit;
            EditButton.Click += async (s, e) => await EditButton_Click();
            EditButton.Enabled = false;
        }

        if (delete != null)
        {
            DeleteButton = delete;
            DeleteButton.Click += async (s, e) => await DeleteButton_Click();
            DeleteButton.Enabled = false;
        }

        if (refresh != null)
        {
            RefreshButton = refresh;
            RefreshButton.Click += async (s, e) => await RefreshData();
        }
    }

    /// <summary>
    /// Setup search functionality
    /// </summary>
    protected void SetupSearch(TextBox searchTextBox)
    {
        SearchTextBox = searchTextBox;
        
        // Debounce search
        System.Windows.Forms.Timer? searchTimer = null;
        SearchTextBox.TextChanged += (s, e) =>
        {
            searchTimer?.Stop();
            searchTimer = new System.Windows.Forms.Timer { Interval = 500 };
            searchTimer.Tick += async (sender, args) =>
            {
                searchTimer.Stop();
                await RefreshData();
            };
            searchTimer.Start();
        };
    }

    /// <summary>
    /// Load data - must be implemented by derived classes
    /// </summary>
    protected abstract Task LoadDataAsync();

    /// <summary>
    /// Refresh data
    /// </summary>
    protected virtual async Task RefreshData()
    {
        await ExecuteAsync(async () =>
        {
            await LoadDataAsync();
        }, "Lỗi khi tải dữ liệu");
    }

    /// <summary>
    /// Add new record
    /// </summary>
    protected virtual async Task AddButton_Click()
    {
        // Override in derived class
        await Task.CompletedTask;
    }

    /// <summary>
    /// Edit selected record
    /// </summary>
    protected virtual async Task EditButton_Click()
    {
        if (DataGridView.SelectedRows.Count == 0)
        {
            MessageHelper.ShowWarning("Vui lòng chọn một dòng để chỉnh sửa.");
            return;
        }
        
        // Override in derived class
        await Task.CompletedTask;
    }

    /// <summary>
    /// Delete selected record
    /// </summary>
    protected virtual async Task DeleteButton_Click()
    {
        if (DataGridView.SelectedRows.Count == 0)
        {
            MessageHelper.ShowWarning("Vui lòng chọn một dòng để xóa.");
            return;
        }

        // Override in derived class
        await Task.CompletedTask;
    }

    /// <summary>
    /// Handle double click on grid row
    /// </summary>
    private async void DataGridView_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            await EditButton_Click();
        }
    }

    /// <summary>
    /// Handle selection changed
    /// </summary>
    private void DataGridView_SelectionChanged(object? sender, EventArgs e)
    {
        var hasSelection = DataGridView.SelectedRows.Count > 0;
        
        if (EditButton != null)
            EditButton.Enabled = hasSelection;
        
        if (DeleteButton != null)
            DeleteButton.Enabled = hasSelection;
    }

    /// <summary>
    /// Get selected item ID
    /// </summary>
    protected Guid? GetSelectedId()
    {
        if (DataGridView.SelectedRows.Count == 0)
            return null;

        var row = DataGridView.SelectedRows[0];
        if (row.Cells["Id"].Value is Guid id)
            return id;

        return null;
    }

    /// <summary>
    /// Get selected item
    /// </summary>
    protected T? GetSelectedItem<T>() where T : class
    {
        if (DataGridView.SelectedRows.Count == 0)
            return null;

        var row = DataGridView.SelectedRows[0];
        return row.DataBoundItem as T;
    }

    /// <summary>
    /// Clear grid
    /// </summary>
    protected void ClearGrid()
    {
        DataGridView.DataSource = null;
    }

    /// <summary>
    /// Bind data to grid
    /// </summary>
    protected void BindData<T>(IEnumerable<T> data)
    {
        DataGridView.DataSource = new BindingSource { DataSource = data.ToList() };
    }
}
