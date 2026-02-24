namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    partial class ItemEditForm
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
            lblItemCode = new Label();
            txtItemCode = new TextBox();
            lblItemName = new Label();
            txtItemName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            chkIsActive = new CheckBox();
            grpManagement = new GroupBox();
            btnManageCategories = new Button();
            btnManagePrices = new Button();
            btnSave = new Button();
            btnCancel = new Button();
            panelButtons = new Panel();
            grpManagement.SuspendLayout();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(115, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Item Details";
            // 
            // lblItemCode
            // 
            lblItemCode.AutoSize = true;
            lblItemCode.Location = new Point(20, 70);
            lblItemCode.Name = "lblItemCode";
            lblItemCode.Size = new Size(68, 15);
            lblItemCode.TabIndex = 1;
            lblItemCode.Text = "Item Code:";
            // 
            // txtItemCode
            // 
            txtItemCode.Location = new Point(20, 90);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.Size = new Size(200, 23);
            txtItemCode.TabIndex = 2;
            txtItemCode.CharacterCasing = CharacterCasing.Upper;
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Location = new Point(20, 130);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(70, 15);
            lblItemName.TabIndex = 3;
            lblItemName.Text = "Item Name:";
            // 
            // txtItemName
            // 
            txtItemName.Location = new Point(20, 150);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(540, 23);
            txtItemName.TabIndex = 4;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(20, 190);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(70, 15);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(20, 210);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(540, 80);
            txtDescription.TabIndex = 6;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(20, 310);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(59, 19);
            chkIsActive.TabIndex = 7;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // grpManagement
            // 
            grpManagement.Controls.Add(btnManageCategories);
            grpManagement.Controls.Add(btnManagePrices);
            grpManagement.Location = new Point(20, 345);
            grpManagement.Name = "grpManagement";
            grpManagement.Size = new Size(540, 90);
            grpManagement.TabIndex = 8;
            grpManagement.TabStop = false;
            grpManagement.Text = "Other Metadata Management";
            // 
            // btnManageCategories
            // 
            btnManageCategories.Location = new Point(20, 30);
            btnManageCategories.Name = "btnManageCategories";
            btnManageCategories.Size = new Size(200, 40);
            btnManageCategories.TabIndex = 0;
            btnManageCategories.Text = "Manage Categories";
            btnManageCategories.UseVisualStyleBackColor = true;
            btnManageCategories.Click += BtnManageCategories_Click;
            // 
            // btnManagePrices
            // 
            btnManagePrices.Location = new Point(240, 30);
            btnManagePrices.Name = "btnManagePrices";
            btnManagePrices.Size = new Size(200, 40);
            btnManagePrices.TabIndex = 1;
            btnManagePrices.Text = "Manage Prices";
            btnManagePrices.UseVisualStyleBackColor = true;
            btnManagePrices.Click += BtnManagePrices_Click;
            // 
            // panelButtons
            // 
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 455);
            panelButtons.Name = "panelButtons";
            panelButtons.Size = new Size(584, 60);
            panelButtons.TabIndex = 9;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(477, 15);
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
            btnSave.Location = new Point(381, 15);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 30);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += BtnSave_Click;
            // 
            // ItemEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 515);
            Controls.Add(panelButtons);
            Controls.Add(grpManagement);
            Controls.Add(chkIsActive);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtItemName);
            Controls.Add(lblItemName);
            Controls.Add(txtItemCode);
            Controls.Add(lblItemCode);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ItemEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Item";
            Load += ItemEditForm_Load;
            grpManagement.ResumeLayout(false);
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblItemCode;
        private TextBox txtItemCode;
        private Label lblItemName;
        private TextBox txtItemName;
        private Label lblDescription;
        private TextBox txtDescription;
        private CheckBox chkIsActive;
        private GroupBox grpManagement;
        private Button btnManageCategories;
        private Button btnManagePrices;
        private Button btnSave;
        private Button btnCancel;
        private Panel panelButtons;
    }
}
