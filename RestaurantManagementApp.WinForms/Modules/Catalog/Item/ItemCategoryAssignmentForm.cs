using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using RestaurantManagementApp.Application.Services.Interfaces.Catalogs;
using RestaurantManagementApp.Domain.Repositories.Interfaces;
using RestaurantManagementApp.Domain.Models.Catalog;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    public partial class ItemCategoryAssignmentForm : Form
    {
        private readonly IItemService _itemService;
        private readonly IItemCategoryService _categoryService;
        private readonly IItemCategoryRepository _categoryRepository;
        private readonly IItemRepository _itemRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly BindingSource _bindingSource = new BindingSource();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Guid ItemId { get; set; }

        public ItemCategoryAssignmentForm(
            IItemService itemService,
            IItemCategoryService categoryService,
            IItemCategoryRepository categoryRepository,
            IItemRepository itemRepository,
            IUnitOfWork unitOfWork)
        {
            _itemService = itemService;
            _categoryService = categoryService;
            _categoryRepository = categoryRepository;
            _itemRepository = itemRepository;
            _unitOfWork = unitOfWork;
            InitializeComponent();
        }

        private async void ItemCategoryAssignmentForm_Load(object sender, EventArgs e)
        {
            try
            {
                await LoadAssignedCategoriesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadAssignedCategoriesAsync()
        {
            try
            {
                var item = await _itemRepository.GetItemWithCategoriesAsync(ItemId);
                if (item == null)
                {
                    MessageBox.Show("Item not found.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                lblItemName.Text = $"Item: {item.ItemName}";

                var categories = item.Categories.Select(c => new
                {
                    c.Id,
                    Code = c.ItemCategoryCode,
                    Name = c.ItemCategoryName,
                    c.Description
                }).ToList();

                _bindingSource.DataSource = categories;
                dgvCategories.DataSource = _bindingSource;

                UpdateButtonStates();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateButtonStates()
        {
            btnRemove.Enabled = dgvCategories.CurrentRow != null;
        }

        private async void BtnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                // Get all categories
                var allCategories = await _categoryService.GetAllAsync();
                var item = await _itemRepository.GetItemWithCategoriesAsync(ItemId);
                if (item == null) return;

                var assignedIds = item.Categories.Select(c => c.Id).ToHashSet();
                var availableCategories = allCategories
                    .Where(c => !assignedIds.Contains(c.Id) && c.IsActive)
                    .ToList();

                if (!availableCategories.Any())
                {
                    MessageBox.Show("No more categories available to add.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Show selection dialog
                var selectForm = new CategorySelectionForm(availableCategories);
                if (selectForm.ShowDialog(this) == DialogResult.OK)
                {
                    var selectedIds = selectForm.SelectedCategoryIds;
                    if (selectedIds.Any())
                    {
                        foreach (var categoryId in selectedIds)
                        {
                            var category = await _categoryRepository.GetByIdAsync(categoryId);
                            if (category != null)
                            {
                                item.Categories.Add(category);
                            }
                        }

                        await _unitOfWork.SaveChangesAsync();
                        await LoadAssignedCategoriesAsync();
                        MessageBox.Show("Categories added successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding categories: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void BtnRemove_Click(object? sender, EventArgs e)
        {
            try
            {
                if (dgvCategories.CurrentRow == null)
                {
                    MessageBox.Show("Please select a category to remove.", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var categoryId = (Guid)dgvCategories.CurrentRow.Cells["Id"].Value;
                var categoryName = dgvCategories.CurrentRow.Cells["Name"].Value.ToString();

                var result = MessageBox.Show(
                    $"Are you sure you want to remove category '{categoryName}' from this item?",
                    "Confirm Remove",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    var item = await _itemRepository.GetItemWithCategoriesAsync(ItemId);
                    if (item != null)
                    {
                        var categoryToRemove = item.Categories.FirstOrDefault(c => c.Id == categoryId);
                        if (categoryToRemove != null)
                        {
                            item.Categories.Remove(categoryToRemove);
                            await _unitOfWork.SaveChangesAsync();
                            await LoadAssignedCategoriesAsync();
                            MessageBox.Show("Category removed successfully.", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing category: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClose_Click(object? sender, EventArgs e)
        {
            this.Close();
        }

        private void DgvCategories_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateButtonStates();
        }
    }
}
