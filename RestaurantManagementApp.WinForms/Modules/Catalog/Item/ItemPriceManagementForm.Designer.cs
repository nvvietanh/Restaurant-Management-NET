namespace RestaurantManagementApp.WinForms.Modules.Catalog.Item
{
    partial class ItemPriceManagementForm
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
            lblItemName = new Label();
            dgvPrices = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colPriceType = new DataGridViewTextBoxColumn();
            colEffectiveFrom = new DataGridViewTextBoxColumn();
            colEffectiveTo = new DataGridViewTextBoxColumn();
            colIsActive = new DataGridViewCheckBoxColumn();
            pnlToolbar = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            panelBottom = new Panel();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvPrices).BeginInit();
            pnlToolbar.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(186, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Item Prices";
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Location = new Point(20, 73);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(37, 15);
            lblItemName.TabIndex = 1;
            lblItemName.Text = "Item: ";
            // 
            // dgvPrices
            // 
            dgvPrices.AllowUserToAddRows = false;
            dgvPrices.AllowUserToDeleteRows = false;
            dgvPrices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPrices.BackgroundColor = Color.White;
            dgvPrices.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrices.Columns.AddRange(new DataGridViewColumn[] { colId, colPrice, colPriceType, colEffectiveFrom, colEffectiveTo, colIsActive });
            dgvPrices.Location = new Point(20, 111);
            dgvPrices.MultiSelect = false;
            dgvPrices.Name = "dgvPrices";
            dgvPrices.ReadOnly = true;
            dgvPrices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrices.Size = new Size(744, 349);
            dgvPrices.TabIndex = 3;
            dgvPrices.CellContentClick += dgvPrices_CellContentClick;
            dgvPrices.SelectionChanged += DgvPrices_SelectionChanged;
            // 
            // colId
            // 
            colId.DataPropertyName = "Id";
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Visible = false;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            colPrice.HeaderText = "Price";
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colPriceType
            // 
            colPriceType.DataPropertyName = "PriceType";
            colPriceType.HeaderText = "Type";
            colPriceType.Name = "colPriceType";
            colPriceType.ReadOnly = true;
            // 
            // colEffectiveFrom
            // 
            colEffectiveFrom.DataPropertyName = "EffectiveFrom";
            colEffectiveFrom.HeaderText = "Effective From";
            colEffectiveFrom.Name = "colEffectiveFrom";
            colEffectiveFrom.ReadOnly = true;
            // 
            // colEffectiveTo
            // 
            colEffectiveTo.DataPropertyName = "EffectiveTo";
            colEffectiveTo.HeaderText = "Effective To";
            colEffectiveTo.Name = "colEffectiveTo";
            colEffectiveTo.ReadOnly = true;
            // 
            // colIsActive
            // 
            colIsActive.DataPropertyName = "IsActive";
            colIsActive.HeaderText = "Active";
            colIsActive.Name = "colIsActive";
            colIsActive.ReadOnly = true;
            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.FromArgb(248, 250, 252);
            pnlToolbar.Controls.Add(btnAdd);
            pnlToolbar.Controls.Add(btnEdit);
            pnlToolbar.Controls.Add(btnDelete);
            pnlToolbar.Controls.Add(lblTitle);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Padding = new Padding(10);
            pnlToolbar.Size = new Size(784, 60);
            pnlToolbar.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(34, 197, 94);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(440, 13);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(100, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += BtnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(59, 130, 246);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(550, 13);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(100, 35);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += BtnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(660, 13);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 35);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += BtnDelete_Click;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnClose);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 480);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(784, 60);
            panelBottom.TabIndex = 4;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(677, 15);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 30);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnClose_Click;
            // 
            // ItemPriceManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 540);
            Controls.Add(panelBottom);
            Controls.Add(dgvPrices);
            Controls.Add(lblItemName);
            Controls.Add(pnlToolbar);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ItemPriceManagementForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Item Price Management";
            Load += ItemPriceManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvPrices).EndInit();
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblItemName;
        private DataGridView dgvPrices;
        private Panel pnlToolbar;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Panel panelBottom;
        private Button btnClose;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colPriceType;
        private DataGridViewTextBoxColumn colEffectiveFrom;
        private DataGridViewTextBoxColumn colEffectiveTo;
        private DataGridViewCheckBoxColumn colIsActive;
    }
}
