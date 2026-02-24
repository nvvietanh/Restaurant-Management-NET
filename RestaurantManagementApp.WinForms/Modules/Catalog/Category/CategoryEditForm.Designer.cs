namespace RestaurantManagementApp.WinForms.Modules.Catalog.Category
{
    partial class CategoryEditForm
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
            lblCategoryCode = new Label();
            txtCategoryCode = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            chkIsActive = new CheckBox();
            lblParentCategory = new Label();
            cmbParentCategory = new ComboBox();
            btnSave = new Button();
            btnCancel = new Button();
            panelButtons = new Panel();
            panelButtons.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(79, 70, 229);
            lblTitle.Location = new Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(152, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Category Details";
            // 
            // lblCategoryCode
            // 
            lblCategoryCode.AutoSize = true;
            lblCategoryCode.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCategoryCode.ForeColor = Color.FromArgb(51, 65, 85);
            lblCategoryCode.Location = new Point(20, 70);
            lblCategoryCode.Name = "lblCategoryCode";
            lblCategoryCode.Size = new Size(92, 17);
            lblCategoryCode.TabIndex = 1;
            lblCategoryCode.Text = "Category Code:";
            // 
            // txtCategoryCode
            // 
            txtCategoryCode.BorderStyle = BorderStyle.FixedSingle;
            txtCategoryCode.Font = new Font("Segoe UI", 10F);
            txtCategoryCode.Location = new Point(20, 92);
            txtCategoryCode.Name = "txtCategoryCode";
            txtCategoryCode.Size = new Size(200, 25);
            txtCategoryCode.TabIndex = 2;
            // 
            // lblCategoryName
            // 
            lblCategoryName.AutoSize = true;
            lblCategoryName.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCategoryName.ForeColor = Color.FromArgb(51, 65, 85);
            lblCategoryName.Location = new Point(20, 130);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Size = new Size(97, 17);
            lblCategoryName.TabIndex = 3;
            lblCategoryName.Text = "Category Name:";
            // 
            // txtCategoryName
            // 
            txtCategoryName.BorderStyle = BorderStyle.FixedSingle;
            txtCategoryName.Font = new Font("Segoe UI", 10F);
            txtCategoryName.Location = new Point(20, 152);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.Size = new Size(440, 25);
            txtCategoryName.TabIndex = 4;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDescription.ForeColor = Color.FromArgb(51, 65, 85);
            lblDescription.Location = new Point(20, 190);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(81, 17);
            lblDescription.TabIndex = 5;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Font = new Font("Segoe UI", 10F);
            txtDescription.Location = new Point(20, 212);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(440, 80);
            txtDescription.TabIndex = 6;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            chkIsActive.ForeColor = Color.FromArgb(51, 65, 85);
            chkIsActive.Location = new Point(20, 310);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(69, 21);
            chkIsActive.TabIndex = 7;
            chkIsActive.Text = "Active";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // lblParentCategory
            // 
            lblParentCategory.AutoSize = true;
            lblParentCategory.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblParentCategory.ForeColor = Color.FromArgb(51, 65, 85);
            lblParentCategory.Location = new Point(20, 350);
            lblParentCategory.Name = "lblParentCategory";
            lblParentCategory.Size = new Size(109, 17);
            lblParentCategory.TabIndex = 8;
            lblParentCategory.Text = "Parent Category:";
            // 
            // cmbParentCategory
            // 
            cmbParentCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParentCategory.FlatStyle = FlatStyle.Flat;
            cmbParentCategory.Font = new Font("Segoe UI", 10F);
            cmbParentCategory.FormattingEnabled = true;
            cmbParentCategory.Location = new Point(20, 372);
            cmbParentCategory.Name = "cmbParentCategory";
            cmbParentCategory.Size = new Size(440, 25);
            cmbParentCategory.TabIndex = 9;
            // 
            // panelButtons
            // 
            panelButtons.BackColor = Color.FromArgb(248, 250, 252);
            panelButtons.Controls.Add(btnCancel);
            panelButtons.Controls.Add(btnSave);
            panelButtons.Dock = DockStyle.Bottom;
            panelButtons.Location = new Point(0, 430);
            panelButtons.Name = "panelButtons";
            panelButtons.Padding = new Padding(10);
            panelButtons.Size = new Size(484, 60);
            panelButtons.TabIndex = 10;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.FromArgb(148, 163, 184);
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(374, 14);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(90, 32);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += BtnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(34, 197, 94);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(278, 14);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(90, 32);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += BtnSave_Click;
            // 
            // CategoryEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(484, 490);
            Controls.Add(panelButtons);
            Controls.Add(cmbParentCategory);
            Controls.Add(lblParentCategory);
            Controls.Add(chkIsActive);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtCategoryName);
            Controls.Add(lblCategoryName);
            Controls.Add(txtCategoryCode);
            Controls.Add(lblCategoryCode);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "CategoryEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Category Management";
            Load += CategoryEditForm_Load;
            panelButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblCategoryCode;
        private TextBox txtCategoryCode;
        private Label lblCategoryName;
        private TextBox txtCategoryName;
        private Label lblDescription;
        private TextBox txtDescription;
        private CheckBox chkIsActive;
        private Label lblParentCategory;
        private ComboBox cmbParentCategory;
        private Button btnSave;
        private Button btnCancel;
        private Panel panelButtons;
    }
}
