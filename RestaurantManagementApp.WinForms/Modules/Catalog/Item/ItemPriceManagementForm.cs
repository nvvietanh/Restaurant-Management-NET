using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    public partial class ItemPriceManagementForm : Form
    {
        private readonly IItemService _itemService;
        private readonly IItemPriceService _priceService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly BindingSource _bindingSource = new BindingSource();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid ItemId { get; set; }

        public ItemPriceManagementForm(
            IItemService itemService,
            IItemPriceService priceService,
            IUnitOfWork unitOfWork)
        {
            _itemService = itemService;
            _priceService = priceService;
            _unitOfWork = unitOfWork;
            InitializeComponent();
        }

        private async void ItemPriceManagementForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadPricesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading prices: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadPricesAsync()
        {
            try
            {
                var item = await _itemService.GetByIdAsync(ItemId);
                if (item == null)
                {
                    MessageBox.Show("Item not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                lblItemName.Text = $"Item: {item.ItemName}";

                var prices = await _priceService.GetByItemAsync(ItemId);
                
                // Sort by EffectiveFrom (newest first) before formatting
                var sortedPrices = prices.OrderByDescending(p => p.EffectiveFrom ?? DateTime.MinValue);
                
                var priceList = sortedPrices.Select(p => new
                {
                    p.Id,
                    Price = $"{p.Price:N0} {p.Currency}",
                    p.PriceType,
                    EffectiveFrom = p.EffectiveFrom?.ToString("yyyy-MM-dd") ?? "",
                    EffectiveTo = p.EffectiveTo?.ToString("yyyy-MM-dd") ?? "",
                    p.IsActive
                }).ToList();

                _bindingSource.DataSource = priceList;
                dgvPrices.DataSource = _bindingSource;

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading prices: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButtonStates()
        {
            var hasSelection = dgvPrices.CurrentRow != null;
            btnEdit.Enabled = hasSelection;
            btnDelete.Enabled = hasSelection;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                var form = Program.GetService<ItemPriceEditForm>();
                form.ItemId = ItemId;
                form.PriceId = null;

                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadPricesAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding price: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnEdit_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvPrices.CurrentRow == null)
                {
                    MessageBox.Show("Please select a price to edit.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var priceId = (Guid)dgvPrices.CurrentRow.Cells["colId"].Value;

                var form = Program.GetService<ItemPriceEditForm>();
                form.ItemId = ItemId;
                form.PriceId = priceId;

                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    await LoadPricesAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error editing price: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnDelete_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvPrices.CurrentRow == null)
                {
                    MessageBox.Show("Please select a price to delete.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var priceId = (Guid)dgvPrices.CurrentRow.Cells["colId"].Value;
                var priceDisplay = dgvPrices.CurrentRow.Cells["colPrice"].Value.ToString();

                var result = MessageBox.Show(
                    $"Are you sure you want to delete price '{priceDisplay}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    await _priceService.DeleteAsync(priceId);
                    await _unitOfWork.SaveChangesAsync();
                    await LoadPricesAsync();
                    MessageBox.Show("Price deleted successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error deleting price: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvPrices_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void dgvPrices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
