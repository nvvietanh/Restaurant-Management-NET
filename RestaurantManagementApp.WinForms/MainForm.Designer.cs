namespace RestaurantManagementApp.WinForms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnLogout = new Button();
            btnSettings = new Button();
            btnReservation = new Button();
            btnCatalog = new Button();
            btnPOS = new Button();
            pnlLogo = new Panel();
            lblLogoSub = new Label();
            lblLogo = new Label();
            pnlMainContent = new Panel();
            pnlSidebar.SuspendLayout();
            pnlLogo.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(15, 23, 42);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnSettings);
            pnlSidebar.Controls.Add(btnReservation);
            pnlSidebar.Controls.Add(btnCatalog);
            pnlSidebar.Controls.Add(btnPOS);
            pnlSidebar.Controls.Add(pnlLogo);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 2, 3, 2);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(219, 667);
            pnlSidebar.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10F);
            btnLogout.ForeColor = Color.FromArgb(239, 68, 68);
            btnLogout.Location = new Point(0, 629);
            btnLogout.Margin = new Padding(3, 2, 3, 2);
            btnLogout.Name = "btnLogout";
            btnLogout.Padding = new Padding(18, 0, 0, 0);
            btnLogout.Size = new Size(219, 38);
            btnLogout.TabIndex = 5;
            btnLogout.Text = "Logout";
            btnLogout.TextAlign = ContentAlignment.MiddleLeft;
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnSettings
            // 
            btnSettings.AutoSize = true;
            btnSettings.Cursor = Cursors.Hand;
            btnSettings.Dock = DockStyle.Top;
            btnSettings.FlatAppearance.BorderSize = 0;
            btnSettings.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            btnSettings.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnSettings.ForeColor = Color.Gray;
            btnSettings.Location = new Point(0, 210);
            btnSettings.Margin = new Padding(3, 2, 3, 2);
            btnSettings.Name = "btnSettings";
            btnSettings.Padding = new Padding(18, 0, 0, 0);
            btnSettings.Size = new Size(219, 45);
            btnSettings.TabIndex = 4;
            btnSettings.Text = "Settings";
            btnSettings.TextAlign = ContentAlignment.MiddleLeft;
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnReservation
            // 
            btnReservation.Cursor = Cursors.Hand;
            btnReservation.Dock = DockStyle.Top;
            btnReservation.FlatAppearance.BorderSize = 0;
            btnReservation.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            btnReservation.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btnReservation.FlatStyle = FlatStyle.Flat;
            btnReservation.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnReservation.ForeColor = Color.White;
            btnReservation.Location = new Point(0, 165);
            btnReservation.Margin = new Padding(3, 2, 3, 2);
            btnReservation.Name = "btnReservation";
            btnReservation.Padding = new Padding(18, 0, 0, 0);
            btnReservation.Size = new Size(219, 45);
            btnReservation.TabIndex = 3;
            btnReservation.Text = "Reservations";
            btnReservation.TextAlign = ContentAlignment.MiddleLeft;
            btnReservation.UseVisualStyleBackColor = true;
            btnReservation.Click += btnReservation_Click;
            // 
            // btnCatalog
            // 
            btnCatalog.Cursor = Cursors.Hand;
            btnCatalog.Dock = DockStyle.Top;
            btnCatalog.FlatAppearance.BorderSize = 0;
            btnCatalog.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            btnCatalog.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btnCatalog.FlatStyle = FlatStyle.Flat;
            btnCatalog.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnCatalog.ForeColor = Color.White;
            btnCatalog.Location = new Point(0, 120);
            btnCatalog.Margin = new Padding(3, 2, 3, 2);
            btnCatalog.Name = "btnCatalog";
            btnCatalog.Padding = new Padding(18, 0, 0, 0);
            btnCatalog.Size = new Size(219, 45);
            btnCatalog.TabIndex = 2;
            btnCatalog.Text = "Catalog";
            btnCatalog.TextAlign = ContentAlignment.MiddleLeft;
            btnCatalog.UseVisualStyleBackColor = true;
            btnCatalog.Click += btnCatalog_Click;
            // 
            // btnPOS
            // 
            btnPOS.Cursor = Cursors.Hand;
            btnPOS.Dock = DockStyle.Top;
            btnPOS.FlatAppearance.BorderSize = 0;
            btnPOS.FlatAppearance.MouseDownBackColor = Color.FromArgb(64, 64, 64);
            btnPOS.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 64, 64);
            btnPOS.FlatStyle = FlatStyle.Flat;
            btnPOS.Font = new Font("Segoe UI Semibold", 10.8F, FontStyle.Bold);
            btnPOS.ForeColor = Color.White;
            btnPOS.Location = new Point(0, 75);
            btnPOS.Margin = new Padding(3, 2, 3, 2);
            btnPOS.Name = "btnPOS";
            btnPOS.Padding = new Padding(18, 0, 0, 0);
            btnPOS.Size = new Size(219, 45);
            btnPOS.TabIndex = 1;
            btnPOS.Text = "POS";
            btnPOS.TextAlign = ContentAlignment.MiddleLeft;
            btnPOS.UseVisualStyleBackColor = true;
            btnPOS.Click += btnPOS_Click;
            // 
            // pnlLogo
            // 
            pnlLogo.Controls.Add(lblLogoSub);
            pnlLogo.Controls.Add(lblLogo);
            pnlLogo.Dock = DockStyle.Top;
            pnlLogo.Location = new Point(0, 0);
            pnlLogo.Margin = new Padding(3, 2, 3, 2);
            pnlLogo.Name = "pnlLogo";
            pnlLogo.Size = new Size(219, 75);
            pnlLogo.TabIndex = 0;
            // 
            // lblLogoSub
            // 
            lblLogoSub.AutoSize = true;
            lblLogoSub.Font = new Font("Segoe UI", 9F);
            lblLogoSub.ForeColor = Color.Gray;
            lblLogoSub.Location = new Point(21, 46);
            lblLogoSub.Name = "lblLogoSub";
            lblLogoSub.Size = new Size(79, 15);
            lblLogoSub.TabIndex = 1;
            lblLogoSub.Text = "#1 Restaurant";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(18, 19);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(70, 30);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "Resto";
            lblLogo.Click += lblLogo_Click;
            // 
            // pnlMainContent
            // 
            pnlMainContent.BackColor = Color.FromArgb(248, 250, 252);
            pnlMainContent.Dock = DockStyle.Fill;
            pnlMainContent.Location = new Point(219, 0);
            pnlMainContent.Margin = new Padding(3, 2, 3, 2);
            pnlMainContent.Name = "pnlMainContent";
            pnlMainContent.Size = new Size(981, 667);
            pnlMainContent.TabIndex = 1;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 667);
            Controls.Add(pnlMainContent);
            Controls.Add(pnlSidebar);
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Restaurant Management App";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlLogo.ResumeLayout(false);
            pnlLogo.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblLogoSub;

        private System.Windows.Forms.Button btnPOS;
        private System.Windows.Forms.Button btnCatalog;
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnLogout;

        private System.Windows.Forms.Panel pnlMainContent;
    }
}
