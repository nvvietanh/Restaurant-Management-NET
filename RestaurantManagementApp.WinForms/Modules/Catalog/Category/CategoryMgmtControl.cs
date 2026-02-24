using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantManagementApp.WinForms.Views;
using RestaurantManagementApp.WinForms.Presenters;
using RestaurantManagementApp.WinForms.ViewModels;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Category
{
    public partial class CategoryMgmtControl : UserControl, ICategoryView
    {
        private readonly BindingSource _bindingSource = new BindingSource();
        private CategoryPresenter? _presenter;
        private bool _isInitialized = false;

        public CategoryMgmtControl()
        {
            InitializeComponent();
            SetupDataGridView();
        }

        /// <summary>
        /// Initialize data when tab is first selected (lazy load)
        /// </summary>
        public async Task InitializeDataAsync()
        {
            if (_isInitialized || DesignMode) return;

            try
            {
                _presenter = Program.GetService<CategoryPresenter>();
                _presenter.BindView(this);
                await _presenter.InitializeAsync();
                _isInitialized = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.DataSource = _bindingSource;
            dgvCategories.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Define columns with responsive FillWeight
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Id", 
                HeaderText = "ID", 
                Visible = false 
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "ItemCategoryCode", 
                HeaderText = "Code",
                MinimumWidth = 100,
                FillWeight = 15  // 15% of space
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "ItemCategoryName", 
                HeaderText = "Category Name",
                MinimumWidth = 150,
                FillWeight = 25  // 25% of space
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Description", 
                HeaderText = "Description",
                MinimumWidth = 200,
                FillWeight = 35  // 35% of space
            });

            dgvCategories.Columns.Add(new DataGridViewCheckBoxColumn 
            { 
                DataPropertyName = "IsActive", 
                HeaderText = "Active",
                MinimumWidth = 60,
                FillWeight = 8,  // 8% of space
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 70
            });

            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "ParentCategoryName", 
                HeaderText = "Parent Category",
                MinimumWidth = 120,
                FillWeight = 17  // 17% of space
            });

            // Update button states on selection change
            UpdateButtonStates();
        }

        public void SetViewModel(CategoryManagementViewModel viewModel)
        {
            if (viewModel == null) return;
            
            _bindingSource.DataSource = viewModel.Categories;
            
            // Bind selection changes
            viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(viewModel.SelectedCategory) && _bindingSource != null)
                {
                    var index = viewModel.Categories.IndexOf(viewModel.SelectedCategory!);
                    if (index >= 0)
                    {
                        _bindingSource.Position = index;
                    }
                }
            };
        }

        public void ShowBusy(bool isBusy)
        {
            this.Cursor = isBusy ? Cursors.WaitCursor : Cursors.Default;
            pnlToolbar.Enabled = !isBusy;
            dgvCategories.Enabled = !isBusy;
        }

        private void UpdateButtonStates()
        {
            var hasSelection = dgvCategories.CurrentRow != null;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private async void BtnRefresh_Click(object? sender, EventArgs e)
        {
            if (_presenter != null)
            {
                await _presenter.RefreshAsync();
            }
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var form = Program.GetService<CategoryEditForm>();
                form.CategoryId = null;
                
                if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    if (_presenter != null)
                    {
                        await _presenter.RefreshAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding category: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is CategoryViewModel category)
                {
                    var form = Program.GetService<CategoryEditForm>();
                    form.CategoryId = category.Id;
                    
                    if (form.ShowDialog(this.FindForm()) == DialogResult.OK)
                    {
                        if (_presenter != null)
                        {
                            await _presenter.RefreshAsync();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a category to edit.", "Info", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing category: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is CategoryViewModel category)
                {
                    var result = MessageBox.Show(
                        $"Are you sure you want to delete category '{category.ItemCategoryName}'?", 
                        "Confirm Delete", 
                        MessageBoxButtons.YesNo, 
                        MessageBoxIcon.Question);
                    
                    if (result == DialogResult.Yes && _presenter != null)
                    {
                        try
                        {
                            await _presenter.DeleteAsync(category.Id);
                            MessageBox.Show("Category deleted successfully.", "Success", 
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (InvalidOperationException ex)
                        {
                            MessageBox.Show(ex.Message, "Cannot Delete", 
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Please select a category to delete.", "Info", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting category: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtonStates();
        }
    }
}
