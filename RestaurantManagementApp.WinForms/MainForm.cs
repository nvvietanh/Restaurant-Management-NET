using RestaurantManagementApp.WinForms.Modules.POS;
using RestaurantManagementApp.WinForms.Modules.Catalog;
using RestaurantManagementApp.WinForms.Modules.Reservations;
using System.ComponentModel;

namespace RestaurantManagementApp.WinForms
{
    using Modules.Catalog;
    using Modules.POS;
    using Modules.Reservations;

    public partial class MainForm : Form
    {
        private readonly Color _colorActive = Color.FromArgb(79, 70, 229);
        private readonly Color _colorInactive = Color.Transparent;

        public MainForm()
        {
            InitializeComponent();

            // config chỉ chạy lúc runtime để ko ảnh hưởng đến design time
            if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                // LoadModule(new POSMainControl(), btnPOS); // TODO: đổi default tab sang POS khi có POS UI
                LoadModule(new CatalogControl(), btnCatalog);
            }
        }

        /// <summary>
        /// Hàm swap giữa các user control trong main content panel
        /// </summary>
        /// <param name="moduleControl">UserControl cần hiển thị</param>
        /// <param name="activeButton">Nút trong sidebar menu để highlight</param>
        private void LoadModule(UserControl moduleControl, Button activeButton)
        {
            // xóa control cũ
            if (pnlMainContent.Controls.Count > 0)
            {
                var old = pnlMainContent.Controls[0];
                pnlMainContent.Controls.Remove(old);

                // khi runtime thì dispose
                if (LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                {
                    old.Dispose();
                }
            }

            // config control mới dock fill trong panel
            moduleControl.Dock = DockStyle.Fill;
            pnlMainContent.Controls.Add(moduleControl);

            // highlight nút menu tương ứng
            ResetNavButtons();
            HighlightButton(activeButton);
        }

        private void ResetNavButtons()
        {
            // reset màu nền về trong suốt
            btnPOS.BackColor = _colorInactive;
            btnCatalog.BackColor = _colorInactive;
            btnReservation.BackColor = _colorInactive;
            btnSettings.BackColor = _colorInactive;
        }

        private void HighlightButton(Button btn)
        {
            btn.BackColor = _colorActive;
        }

        #region Event handlers

        private void btnPOS_Click(object sender, EventArgs e)
        {
            LoadModule(new POSMainControl(), btnPOS);
        }

        private void btnCatalog_Click(object sender, EventArgs e)
        {
            LoadModule(new CatalogControl(), btnCatalog);
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            LoadModule(new ReservationControl(), btnReservation);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Under development", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ResetNavButtons();
            HighlightButton(btnSettings);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );
            if (result == DialogResult.Yes)
            {
                this.Close(); // TODO: switch to Login Form
            }
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }
        #endregion
    }
}
