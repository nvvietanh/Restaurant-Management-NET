namespace RestaurantManagementApp.WinForms.Modules.Catalog
{
    partial class CatalogControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            tabControlCatalog = new TabControl();
            tabPageItems = new TabPage();
            itemMgmtControl1 = new Item.ItemMgmtControl();
            tabPageCategories = new TabPage();
            categoryMgmtControl1 = new Category.CategoryMgmtControl();
            tabPageModifiers = new TabPage();
            pnlHeader.SuspendLayout();
            tabControlCatalog.SuspendLayout();
            tabPageItems.SuspendLayout();
            tabPageCategories.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(30, 41, 59);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new Padding(20, 15, 20, 15);
            pnlHeader.Size = new Size(1012, 70);
            pnlHeader.TabIndex = 1;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(972, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Catalog Management";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tabControlCatalog
            // 
            tabControlCatalog.Controls.Add(tabPageItems);
            tabControlCatalog.Controls.Add(tabPageCategories);
            tabControlCatalog.Controls.Add(tabPageModifiers);
            tabControlCatalog.Dock = DockStyle.Fill;
            tabControlCatalog.Font = new Font("Segoe UI", 10F);
            tabControlCatalog.Location = new Point(0, 70);
            tabControlCatalog.Name = "tabControlCatalog";
            tabControlCatalog.Padding = new Point(12, 6);
            tabControlCatalog.SelectedIndex = 0;
            tabControlCatalog.Size = new Size(1012, 529);
            tabControlCatalog.TabIndex = 0;
            // 
            // tabPageItems
            // 
            tabPageItems.BackColor = Color.FromArgb(241, 245, 249);
            tabPageItems.Controls.Add(itemMgmtControl1);
            tabPageItems.Location = new Point(4, 32);
            tabPageItems.Name = "tabPageItems";
            tabPageItems.Padding = new Padding(10);
            tabPageItems.Size = new Size(1004, 493);
            tabPageItems.TabIndex = 0;
            tabPageItems.Text = "Items/Dishes";
            tabPageItems.UseVisualStyleBackColor = false;
            // 
            // itemMgmtControl1
            // 
            itemMgmtControl1.BackColor = Color.White;
            itemMgmtControl1.Dock = DockStyle.Fill;
            itemMgmtControl1.Location = new Point(10, 10);
            itemMgmtControl1.Name = "itemMgmtControl1";
            itemMgmtControl1.Size = new Size(984, 473);
            itemMgmtControl1.TabIndex = 0;
            // 
            // tabPageCategories
            // 
            tabPageCategories.BackColor = Color.FromArgb(241, 245, 249);
            tabPageCategories.Controls.Add(categoryMgmtControl1);
            tabPageCategories.Location = new Point(4, 32);
            tabPageCategories.Name = "tabPageCategories";
            tabPageCategories.Padding = new Padding(10);
            tabPageCategories.Size = new Size(1004, 493);
            tabPageCategories.TabIndex = 1;
            tabPageCategories.Text = "Categories";
            tabPageCategories.UseVisualStyleBackColor = false;
            // 
            // categoryMgmtControl1
            // 
            categoryMgmtControl1.BackColor = Color.White;
            categoryMgmtControl1.Dock = DockStyle.Fill;
            categoryMgmtControl1.Location = new Point(10, 10);
            categoryMgmtControl1.Name = "categoryMgmtControl1";
            categoryMgmtControl1.Size = new Size(984, 473);
            categoryMgmtControl1.TabIndex = 0;
            // 
            // tabPageModifiers
            // 
            tabPageModifiers.BackColor = Color.FromArgb(241, 245, 249);
            tabPageModifiers.Location = new Point(4, 32);
            tabPageModifiers.Name = "tabPageModifiers";
            tabPageModifiers.Padding = new Padding(10);
            tabPageModifiers.Size = new Size(1004, 493);
            tabPageModifiers.TabIndex = 2;
            tabPageModifiers.Text = "Item Modifiers";
            tabPageModifiers.UseVisualStyleBackColor = false;
            // 
            // CatalogControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            Controls.Add(tabControlCatalog);
            Controls.Add(pnlHeader);
            MinimumSize = new Size(700, 400);
            Name = "CatalogControl";
            Size = new Size(1012, 599);
            pnlHeader.ResumeLayout(false);
            tabControlCatalog.ResumeLayout(false);
            tabPageItems.ResumeLayout(false);
            tabPageCategories.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Label lblTitle;
        private TabControl tabControlCatalog;
        private TabPage tabPageItems;
        private TabPage tabPageCategories;
        private TabPage tabPageModifiers;
        private Item.ItemMgmtControl itemMgmtControl1;
        private Category.CategoryMgmtControl categoryMgmtControl1;
    }
}
