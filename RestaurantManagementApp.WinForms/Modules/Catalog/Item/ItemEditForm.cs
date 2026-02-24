using System;
using System.ComponentModel;
using System.Windows.Forms;
using RestaurantManagementApp.WinForms.Presenters;
using RestaurantManagementApp.WinForms.ViewModels;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    public partial class ItemEditForm : Form
    {
        private readonly CatalogPresenter _presenter;
        private readonly IItemService _itemService;
        private readonly IUnitOfWork _unitOfWork;
        private ItemViewModel? _currentItem;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid? ItemId { get; set; }

        public ItemEditForm(CatalogPresenter presenter, IItemService itemService, IUnitOfWork unitOfWork)
        {
            _presenter = presenter;
            _itemService = itemService;
            _unitOfWork = unitOfWork;
            InitializeComponent();
            
            // Disable management buttons until item is saved
            if (!ItemId.HasValue)
            {
                btnManageCategories.Enabled = false;
                btnManagePrices.Enabled = false;
            }
        }

        private async void ItemEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (ItemId.HasValue)
                {
                    lblTitle.Text = "Edit Item";
                    this.Text = "Edit Item";
                    await LoadItemAsync(ItemId.Value);
                }
                else
                {
                    lblTitle.Text = "Add New Item";
                    this.Text = "Add Item";
                    _currentItem = new ItemViewModel
                    {
                        IsActive = true
                    };
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading form: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private async Task LoadItemAsync(Guid id)
        {
            try
            {
                var itemDto = await _itemService.GetByIdAsync(id);
                if (itemDto == null)
                {
                    MessageBox.Show("Item not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return;
                }

                // Map DTO to ViewModel
                _currentItem = new ItemViewModel
                {
                    Id = itemDto.Id,
                    Code = itemDto.ItemCode,
                    Name = itemDto.ItemName,
                    Description = itemDto.Description,
                    IsActive = itemDto.IsActive,
                    CategoryIds = itemDto.CategoryIds,
                    CategoryNames = itemDto.CategoryNames,
                    CurrentPrice = itemDto.CurrentPrice,
                    CurrentPriceEffectiveFrom = itemDto.CurrentPriceEffectiveFrom,
                    Currency = itemDto.Currency
                };

                BindDataToForm();
                
                // Enable management buttons for existing items
                btnManageCategories.Enabled = true;
                btnManagePrices.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void BindDataToForm()
        {
            if (_currentItem == null) return;

            txtItemCode.Text = _currentItem.Code;
            txtItemName.Text = _currentItem.Name;
            txtDescription.Text = _currentItem.Description ?? string.Empty;
            chkIsActive.Checked = _currentItem.IsActive;
        }

        private void BindFormToData()
        {
            if (_currentItem == null) return;

            _currentItem.Code = txtItemCode.Text.Trim();
            _currentItem.Name = txtItemName.Text.Trim();
            _currentItem.Description = txtDescription.Text.Trim();
            _currentItem.IsActive = chkIsActive.Checked;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtItemCode.Text))
                {
                    MessageBox.Show("Please enter an item code.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemCode.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtItemName.Text))
                {
                    MessageBox.Show("Please enter an item name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemName.Focus();
                    return;
                }

                BindFormToData();

                btnSave.Enabled = false;
                btnCancel.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                if (ItemId.HasValue)
                {
                    // Update existing item via Presenter
                    var updated = await _presenter.EditAsync(_currentItem!);
                    if (updated != null)
                    {
                        _currentItem = updated;
                        ItemId = updated.Id;
                    }
                    await _unitOfWork.SaveChangesAsync();
                    MessageBox.Show("Item updated successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Create new item via Presenter
                    var created = await _presenter.CreateAsync(_currentItem!);
                    if (created != null)
                    {
                        _currentItem = created;
                        ItemId = created.Id;
                        
                        // Enable management buttons after creation
                        btnManageCategories.Enabled = true;
                        btnManagePrices.Enabled = true;
                        
                        lblTitle.Text = "Edit Item";
                        this.Text = "Edit Item";
                    }
                    await _unitOfWork.SaveChangesAsync();
                    MessageBox.Show("Item created successfully. You can now manage categories and prices.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Don't close, allow user to manage categories/prices
                // this.DialogResult = DialogResult.OK;
                // this.Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                this.Cursor = Cursors.Default;
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK; // Changed to OK to trigger refresh
            this.Close();
        }

        private void BtnManageCategories_Click(object? sender, EventArgs e)
        {
            if (!ItemId.HasValue)
            {
                MessageBox.Show("Please save the item first before managing categories.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var form = Program.GetService<ItemCategoryAssignmentForm>();
                form.ItemId = ItemId.Value;
                form.ShowDialog(this);
                
                // Reload item to refresh category info
                _ = LoadItemAsync(ItemId.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening category management: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnManagePrices_Click(object? sender, EventArgs e)
        {
            if (!ItemId.HasValue)
            {
                MessageBox.Show("Please save the item first before managing prices.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var form = Program.GetService<ItemPriceManagementForm>();
                form.ItemId = ItemId.Value;
                form.ShowDialog(this);
                
                // Reload item to refresh price info
                _ = LoadItemAsync(ItemId.Value);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening price management: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
