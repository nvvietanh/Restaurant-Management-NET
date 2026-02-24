using System;
using System.Windows.Forms;

namespace RestaurantManagementApp.WinForms.Modules.Catalog
{
    public partial class CatalogControl : UserControl
    {
        public CatalogControl()
        {
            InitializeComponent();
            this.VisibleChanged += CatalogControl_VisibleChanged;
            tabControlCatalog.SelectedIndexChanged += TabControlCatalog_SelectedIndexChanged;
        }

        private async void CatalogControl_VisibleChanged(object? sender, EventArgs e)
        {
            // Load first tab when control becomes visible (better UX than Load event)
            if (this.Visible && !DesignMode)
            {
                this.VisibleChanged -= CatalogControl_VisibleChanged; // Only run once
                await LoadCurrentTabDataAsync();
            }
        }

        private async void TabControlCatalog_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Load data when tab is switched
            await LoadCurrentTabDataAsync();
        }

        private async Task LoadCurrentTabDataAsync()
        {
            if (DesignMode) return;

            try
            {
                switch (tabControlCatalog.SelectedIndex)
                {
                    case 0: // Items tab
                        await itemMgmtControl1.InitializeDataAsync();
                        break;
                    case 1: // Categories tab
                        await categoryMgmtControl1.InitializeDataAsync();
                        break;
                    case 2: // Modifiers tab (not implemented yet)
                        // TODO: await modifierMgmtControl1.InitializeDataAsync();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading tab data: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
