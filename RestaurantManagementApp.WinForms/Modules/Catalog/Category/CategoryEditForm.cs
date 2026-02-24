using System;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.WinForms.ViewModels;
using RestaurantManagementApp.WinForms.Presenters;
using RestaurantManagementApp.Domain.Repositories.Interfaces;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Category
{
    public partial class CategoryEditForm : Form
    {
        private readonly IItemCategoryService _categoryService;
        private readonly CategoryPresenter _presenter;
        private readonly IUnitOfWork _unitOfWork;
        private CategoryViewModel? _currentCategory;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid? CategoryId { get; set; }

        public CategoryEditForm(
            IItemCategoryService categoryService, 
            CategoryPresenter presenter,
            IUnitOfWork unitOfWork)
        {
            _categoryService = categoryService;
            _presenter = presenter;
            _unitOfWork = unitOfWork;
            InitializeComponent();
        }

        private async void CategoryEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadParentCategoriesAsync();

                if (CategoryId.HasValue)
                {
                    lblTitle.Text = "Edit Category";
                    this.Text = "Edit Category";
                    await LoadCategoryAsync(CategoryId.Value);
                }
                else
                {
                    lblTitle.Text = "Add New Category";
                    this.Text = "Add Category";
                    _currentCategory = new CategoryViewModel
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

        private async Task LoadParentCategoriesAsync()
        {
            try
            {
                var categories = await _categoryService.GetAllAsync();
                
                // Create a list for ComboBox with "None" option
                var items = new System.Collections.Generic.List<ComboBoxItem>
                {
                    new ComboBoxItem { Id = null, Name = "(None)" }
                };
                
                items.AddRange(categories
                    .Where(c => !CategoryId.HasValue || c.Id != CategoryId.Value) // Exclude self
                    .Select(c => new ComboBoxItem { Id = c.Id, Name = c.ItemCategoryName }));

                cmbParentCategory.DisplayMember = "Name";
                cmbParentCategory.ValueMember = "Id";
                cmbParentCategory.DataSource = items;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading parent categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadCategoryAsync(Guid id)
        {
            try
            {
                var dto = await _categoryService.GetByIdAsync(id);
                if (dto == null)
                {
                    MessageBox.Show("Category not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.DialogResult = DialogResult.Cancel;
                    this.Close();
                    return;
                }

                _currentCategory = new CategoryViewModel
                {
                    Id = dto.Id,
                    ItemCategoryCode = dto.ItemCategoryCode,
                    ItemCategoryName = dto.ItemCategoryName,
                    Description = dto.Description,
                    IsActive = dto.IsActive,
                    ParentCategoryId = dto.ParentCategoryId
                };

                BindDataToForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void BindDataToForm()
        {
            if (_currentCategory == null) return;

            txtCategoryCode.Text = _currentCategory.ItemCategoryCode;
            txtCategoryName.Text = _currentCategory.ItemCategoryName;
            txtDescription.Text = _currentCategory.Description ?? string.Empty;
            chkIsActive.Checked = _currentCategory.IsActive;

            // Set parent category
            if (_currentCategory.ParentCategoryId.HasValue)
            {
                var item = cmbParentCategory.Items.Cast<ComboBoxItem>()
                    .FirstOrDefault(i => i.Id == _currentCategory.ParentCategoryId);
                if (item != null)
                {
                    cmbParentCategory.SelectedItem = item;
                }
            }
            else
            {
                cmbParentCategory.SelectedIndex = 0; // Select "None"
            }
        }

        private void BindFormToData()
        {
            if (_currentCategory == null) return;

            _currentCategory.ItemCategoryCode = txtCategoryCode.Text.Trim();
            _currentCategory.ItemCategoryName = txtCategoryName.Text.Trim();
            _currentCategory.Description = txtDescription.Text.Trim();
            _currentCategory.IsActive = chkIsActive.Checked;
            _currentCategory.ParentCategoryId = (cmbParentCategory.SelectedItem as ComboBoxItem)?.Id;
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtCategoryCode.Text))
                {
                    MessageBox.Show("Please enter a category code.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCategoryCode.Focus();
                    return;
                }
                
                if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
                {
                    MessageBox.Show("Please enter a category name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCategoryName.Focus();
                    return;
                }

                BindFormToData();

                btnSave.Enabled = false;
                btnCancel.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                if (CategoryId.HasValue)
                {
                    await _presenter.UpdateAsync(_currentCategory!);
                    MessageBox.Show("Category updated successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    await _presenter.CreateAsync(_currentCategory!);
                    MessageBox.Show("Category created successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving category: {ex.Message}", "Error",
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

        // Helper class for ComboBox items
        private class ComboBoxItem
        {
            public Guid? Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }
    }
}
