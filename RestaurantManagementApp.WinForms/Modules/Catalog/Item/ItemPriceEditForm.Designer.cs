namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    partial class ItemPriceEditForm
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
            lblTitle = new Label();
            lblPrice = new Label();
            txtPrice = new TextBox();
            lblCurrency = new Label();
            cmbCurrency = new ComboBox();
            lblPriceType = new Label();
            cmbPriceType = new ComboBox();
            lblEffectiveFrom = new Label();
            dtpEffectiveFrom = new DateTimePicker();
            lblEffectiveTo = new Label();
            dtpEffectiveTo = new DateTimePicker();
            chkIsActive = new CheckBox();
            chkHasEffectiveFrom = new CheckBox();
            chkHasEffectiveTo = new CheckBox();
            panelButtons = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(119, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Price Details";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(20, 70);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(36, 15);
            lblPrice.TabIndex = 1;
            lblPrice.Text = "Price:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(20, 90);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(200, 23);
            txtPrice.TabIndex = 2;
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Location = new Point(240, 70);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(58, 15);
            lblCurrency.TabIndex = 3;
            lblCurrency.Text = "Currency:";
            // 
            // cmbCurrency
            // 
            cmbCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCurrency.FormattingEnabled = true;
            cmbCurrency.Location = new Point(240, 90);
            cmbCurrency.Name = "cmbCurrency";
            cmbCurrency.Size = new Size(120, 23);
            cmbCurrency.TabIndex = 4;
            // 
            // lblPriceType
            // 
            lblPriceType.AutoSize = true;
            lblPriceType.Location = new Point(20, 130);
            lblPriceType.Name = "lblPriceType";
            lblPriceType.Size = new Size(65, 15);
            lblPriceType.TabIndex = 5;
            lblPriceType.Text = "Price Type:";
            // 
            // cmbPriceType
            // 
            cmbPriceType.FormattingEnabled = true;
            cmbPriceType.Location = new Point(20, 150);
            cmbPriceType.Name = "cmbPriceType";
            cmbPriceType.Size = new Size(200, 23);
            cmbPriceType.TabIndex = 6;
            // 
            // chkHasEffectiveFrom
            // 
            chkHasEffectiveFrom.AutoSize = true;
            chkHasEffectiveFrom.Location = new Point(20, 195);
            chkHasEffectiveFrom.Name = "chkHasEffectiveFrom";
            chkHasEffectiveFrom.Size = new Size(105, 19);
            chkHasEffectiveFrom.TabIndex = 7;
            chkHasEffectiveFrom.Text = "Effective From:";
            chkHasEffectiveFrom.UseVisualStyleBackColor = true;
            chkHasEffectiveFrom.CheckedChanged += ChkHasEffectiveFrom_CheckedChanged;
            // 
            // lblEffectiveFrom
            // 
            lblEffectiveFrom.AutoSize = true;
            lblEffectiveFrom.Location = new Point(40, 220);
            lblEffectiveFrom.Name = "lblEffectiveFrom";
            lblEffectiveFrom.Size = new Size(36, 15);
            lblEffectiveFrom.TabIndex = 8;
            lblEffectiveFrom.Text = "Date:";
            // 
            // dtpEffectiveFrom
            // 
            dtpEffectiveFrom.Format = DateTimePickerFormat.Short;
            dtpEffectiveFrom.Location = new Point(80, 216);
            dtpEffectiveFrom.Name = "dtpEffectiveFrom";
            dtpEffectiveFrom.Size = new Size(140, 23);
            dtpEffectiveFrom.TabIndex = 9;
            // 
            // chkHasEffectiveTo
            // 
            chkHasEffectiveTo.AutoSize = true;
            chkHasEffectiveTo.Location = new Point(20, 255);
            chkHasEffectiveTo.Name = "chkHasEffectiveTo";
            chkHasEffectiveTo.Size = new Size(93, 19);
            chkHasEffectiveTo.TabIndex = 10;
            chkHasEffectiveTo.Text = "Effective To:";
            chkHasEffectiveTo.UseVisualStyleBackColor = true;
            chkHasEffectiveTo.CheckedChanged += ChkHasEffectiveTo_CheckedChanged;
            // 
            // lblEffectiveTo
            // 
            lblEffectiveTo.AutoSize = true;
            lblEffectiveTo.Location = new Point(40, 280);
            lblEffectiveTo.Name = "lblEffectiveTo";
            lblEffectiveTo.Size = new Size(36, 15);
            lblEffectiveTo.TabIndex = 11;
            lblEffectiveTo.Text = "Date:";
            // 
            // dtpEffectiveTo
            // 
            dtpEffectiveTo.Enabled = false;
            dtpEffectiveTo.Format = DateTimePickerFormat.Short;
            dtpEffectiveTo.Location = new Point(80, 276);
            dtpEffectiveTo.Name = "dtpEffectiveTo";
            dtpEffectiveTo.Size = new Size(140, 23);
            dtpEffectiveTo.TabIndex = 12;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(20, 320);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(59, 19);
            chkIsActive.TabIndex = 13;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 370);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(384, 60);
            panelButtons.TabIndex = 14;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(277, 15);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 30);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(181, 15);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 30);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // ItemPriceEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 430);
            Controls.Add(panelButtons);
            Controls.Add(chkIsActive);
            Controls.Add(dtpEffectiveTo);
            Controls.Add(lblEffectiveTo);
            Controls.Add(chkHasEffectiveTo);
            Controls.Add(dtpEffectiveFrom);
            Controls.Add(lblEffectiveFrom);
            Controls.Add(chkHasEffectiveFrom);
            Controls.Add(cmbPriceType);
            Controls.Add(lblPriceType);
            Controls.Add(cmbCurrency);
            Controls.Add(lblCurrency);
            Controls.Add(txtPrice);
            Controls.Add(lblPrice);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ItemPriceEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Price";
            Load += ItemPriceEditForm_Load;
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblPrice;
        private TextBox txtPrice;
        private Label lblCurrency;
        private ComboBox cmbCurrency;
        private Label lblPriceType;
        private ComboBox cmbPriceType;
        private CheckBox chkHasEffectiveFrom;
        private Label lblEffectiveFrom;
        private DateTimePicker dtpEffectiveFrom;
        private CheckBox chkHasEffectiveTo;
        private Label lblEffectiveTo;
        private DateTimePicker dtpEffectiveTo;
        private CheckBox chkIsActive;
        private Panel panelButtons;
        private Button btnCancel;
        private Button btnSave;
    }
}
