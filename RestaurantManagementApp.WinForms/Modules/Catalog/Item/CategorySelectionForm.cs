using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using RestaurantManagementApp.Application.DTOs.Catalog;

namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    /// <summary>
    /// Form chọn các category cho 1 item
    /// </summary>
    public partial class CategorySelectionForm : Form
    {
        private readonly BindingSource _bindingSource = new BindingSource();
        public List<Guid> SelectedCategoryIds { get; private set; } = new();

        public CategorySelectionForm(IEnumerable<ItemCategoryDto> availableCategories)
        {
            InitializeComponent();
            
            var categories = availableCategories.Select(c => new
            {
                c.Id,
                Code = c.ItemCategoryCode,
                Name = c.ItemCategoryName,
                c.Description,
                Selected = false
            }).ToList();

            _bindingSource.DataSource = categories;
            dgvCategories.DataSource = _bindingSource;
        }

        private void BtnOK_Click(object? sender, EventArgs e)
        {
            SelectedCategoryIds.Clear();
            
            foreach (DataGridViewRow row in dgvCategories.Rows)
            {
                var cell = row.Cells["colSelected"] as DataGridViewCheckBoxCell;
                if (cell != null && cell.Value != null && (bool)cell.Value)
                {
                    SelectedCategoryIds.Add((Guid)row.Cells["colId"].Value);
                }
            }

            if (!SelectedCategoryIds.Any())
            {
                MessageBox.Show("Please select at least one category.", "Info",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
