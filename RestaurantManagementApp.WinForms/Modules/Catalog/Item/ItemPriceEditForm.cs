using System;
using System.ComponentModel;
using System.Windows.Forms;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Application.DTOs.Catalog;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    public partial class ItemPriceEditForm : Form
    {
        private readonly IItemPriceService _priceService;
        private readonly IUnitOfWork _unitOfWork;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid ItemId { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid? PriceId { get; set; }

        public ItemPriceEditForm(IItemPriceService priceService, IUnitOfWork unitOfWork)
        {
            _priceService = priceService;
            _unitOfWork = unitOfWork;
            InitializeComponent();
            
            // Setup price type combo
            cmbPriceType.Items.AddRange(new object[] 
            { 
                "Normal", 
                "HappyHour", 
                "Takeaway", 
                "Online", 
                "Delivery",
                "VIP"
            });
            cmbPriceType.SelectedIndex = 0;
            
            // Setup currency combo
            cmbCurrency.Items.AddRange(new object[] { "VND", "USD", "EUR" });
            cmbCurrency.SelectedIndex = 0;
            
            // Set default dates
            dtpEffectiveFrom.Value = DateTime.Now;
            chkHasEffectiveFrom.Checked = true;
            chkHasEffectiveTo.Checked = false;
        }

        private async void ItemPriceEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                if (PriceId.HasValue)
                {
                    lblTitle.Text = "Edit Price";
                    this.Text = "Edit Price";
                    await LoadPriceAsync(PriceId.Value);
                }
                else
                {
                    lblTitle.Text = "Add New Price";
                    this.Text = "Add Price";
                    chkIsActive.Checked = true;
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

        private async Task LoadPriceAsync(Guid id)
        {
            try
            {
                var price = await _priceService.GetByIdAsync(id);
                if (price == null)
                {
                    MessageBox.Show("Price not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return;
                }

                txtPrice.Text = price.Price.ToString();
                cmbCurrency.Text = price.Currency;
                cmbPriceType.Text = price.PriceType ?? "Normal";
                chkIsActive.Checked = price.IsActive;

                if (price.EffectiveFrom.HasValue)
                {
                    chkHasEffectiveFrom.Checked = true;
                    dtpEffectiveFrom.Value = price.EffectiveFrom.Value;
                }
                else
                {
                    chkHasEffectiveFrom.Checked = false;
                }

                if (price.EffectiveTo.HasValue)
                {
                    chkHasEffectiveTo.Checked = true;
                    dtpEffectiveTo.Value = price.EffectiveTo.Value;
                }
                else
                {
                    chkHasEffectiveTo.Checked = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading price: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtPrice.Text))
                {
                    MessageBox.Show("Please enter a price.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text, out decimal price) || price <= 0)
                {
                    MessageBox.Show("Please enter a valid price (greater than 0).", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }

                btnSave.Enabled = false;
                btnCancel.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                if (PriceId.HasValue)
                {
                    // Update existing price
                    var updateDto = new UpdateItemPriceDto
                    {
                        Id = PriceId.Value,
                        Price = price,
                        Currency = cmbCurrency.Text,
                        PriceType = cmbPriceType.Text,
                        EffectiveFrom = chkHasEffectiveFrom.Checked ? dtpEffectiveFrom.Value : null,
                        EffectiveTo = chkHasEffectiveTo.Checked ? dtpEffectiveTo.Value : null,
                        IsActive = chkIsActive.Checked
                    };

                    await _priceService.UpdateAsync(updateDto);
                    await _unitOfWork.SaveChangesAsync();
                    MessageBox.Show("Price updated successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Create new price
                    var createDto = new CreateItemPriceDto
                    {
                        ItemId = ItemId,
                        Price = price,
                        Currency = cmbCurrency.Text,
                        PriceType = cmbPriceType.Text,
                        EffectiveFrom = chkHasEffectiveFrom.Checked ? dtpEffectiveFrom.Value : null,
                        EffectiveTo = chkHasEffectiveTo.Checked ? dtpEffectiveTo.Value : null,
                        IsActive = chkIsActive.Checked
                    };

                    await _priceService.CreateAsync(createDto);
                    await _unitOfWork.SaveChangesAsync();
                    MessageBox.Show("Price created successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving price: {ex.Message}", "Error",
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
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void ChkHasEffectiveFrom_CheckedChanged(object? sender, EventArgs e)
        {
            dtpEffectiveFrom.Enabled = chkHasEffectiveFrom.Checked;
        }

        private void ChkHasEffectiveTo_CheckedChanged(object? sender, EventArgs e)
        {
            dtpEffectiveTo.Enabled = chkHasEffectiveTo.Checked;
        }
    }
}
