using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantManagementApp.WinForms.Views;
using RestaurantManagementApp.WinForms.Presenters;
using RestaurantManagementApp.WinForms.ViewModels;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    public partial class ItemMgmtControl : UserControl, ICatalogView
    {
        private readonly BindingSource _bindingSource = new BindingSource();
        private CatalogPresenter? _presenter;
        private bool _isInitialized = false;

        public ItemMgmtControl()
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
                _presenter = Program.GetService<CatalogPresenter>();
                _presenter.BindView(this);
                await _presenter.InitializeAsync();
                _isInitialized = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading items: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            dgvItems.AutoGenerateColumns = false;
            dgvItems.DataSource = _bindingSource;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Define columns with responsive FillWeight
            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Id", 
                HeaderText = "ID", 
                Visible = false 
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Code", 
                HeaderText = "Code",
                MinimumWidth = 80,
                FillWeight = 10  // 10% of space
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Name", 
                HeaderText = "Name",
                MinimumWidth = 150,
                FillWeight = 20  // 20% of space
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "Description", 
                HeaderText = "Description",
                MinimumWidth = 200,
                FillWeight = 30  // 30% of space
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "CategoriesDisplay", 
                HeaderText = "Categories",
                MinimumWidth = 150,
                FillWeight = 20  // 20% of space
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "PriceDisplay", 
                HeaderText = "Current Price",
                MinimumWidth = 100,
                FillWeight = 10  // 10% of space
            });

            dgvItems.Columns.Add(new DataGridViewTextBoxColumn 
            { 
                DataPropertyName = "CurrentPriceEffectiveFrom", 
                HeaderText = "Price From",
                MinimumWidth = 90,
                FillWeight = 8,  // 8% of space
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd" }
            });

            dgvItems.Columns.Add(new DataGridViewCheckBoxColumn 
            { 
                DataPropertyName = "IsActive", 
                HeaderText = "Active",
                MinimumWidth = 60,
                FillWeight = 6,  // 6% of space
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 70
            });

            // Update button states on selection change
            UpdateButtonStates();
        }

        public void SetViewModel(CatalogViewModel viewModel)
        {
            if (viewModel == null) return;
            
            _bindingSource.DataSource = viewModel.Items;
            
            // Bind selection changes
            viewModel.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(viewModel.SelectedItem) && _bindingSource != null)
                {
                    var index = viewModel.Items.IndexOf(viewModel.SelectedItem!);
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
            dgvItems.Enabled = !isBusy;
        }

        private void UpdateButtonStates()
        {
            var hasSelection = dgvItems.CurrentRow != null;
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
                var form = Program.GetService<ItemEditForm>();
                form.ItemId = null;
                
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
                MessageBox.Show($"Error adding item: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is ItemViewModel item)
                {
                    var form = Program.GetService<ItemEditForm>();
                    form.ItemId = item.Id;
                    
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
                    MessageBox.Show("Please select an item to edit.", "Info", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing item: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_bindingSource.Current is ItemViewModel item)
                {
                    var result = MessageBox.Show(
                        $"Are you sure you want to delete '{item.Name}'?", 
                        "Confirm Delete", 
                        MessageBoxButtons.YesNo, 
                        MessageBoxIcon.Question);
                    
                    if (result == DialogResult.Yes && _presenter != null)
                    {
                        await _presenter.DeleteAsync(item.Id);
                    }
                }
                else
                {
                    MessageBox.Show("Please select an item to delete.", "Info", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting item: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvItems_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtonStates();
        }
    }
}
