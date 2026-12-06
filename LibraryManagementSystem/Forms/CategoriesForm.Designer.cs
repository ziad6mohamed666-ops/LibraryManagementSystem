using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class CategoriesForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private Panel pnlTreeCard = null!;
        private Label lblTreeTitle = null!;
        private TreeView tvCategories = null!;
        private Label lblSelectedPath = null!;
        private TextBox txtSelectedPath = null!;
        private Button btnExpandAll = null!;
        private Button btnCollapseAll = null!;
        private Button btnRemoveCategory = null!;

        private GroupBox grpAddCategory = null!;
        private Label lblParentCategory = null!;
        private ComboBox cmbParentCategory = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblIconType = null!;
        private ComboBox cmbCategoryIcon = null!;
        private Label lblCategoryDesc = null!;
        private TextBox txtCategoryDesc = null!;
        private Button btnAddCategory = null!;

        private Panel pnlCategoryBooks = null!;
        private Label lblCategoryBooksTitle = null!;
        private ListView lvCategoryBooks = null!;
        private ColumnHeader colCatBookId = null!;
        private ColumnHeader colCatBookTitle = null!;
        private ColumnHeader colCatBookAuthor = null!;
        private ColumnHeader colCatBookCat = null!;
        private ColumnHeader colCatBookAvail = null!;
        private Label lblCategoryBooksCount = null!;
        private LinkLabel lnkGoToBooks = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlBody = new Panel();
            pnlTreeCard = new Panel();
            btnRemoveCategory = new Button();
            btnCollapseAll = new Button();
            btnExpandAll = new Button();
            txtSelectedPath = new TextBox();
            lblSelectedPath = new Label();
            tvCategories = new TreeView();
            lblTreeTitle = new Label();

            grpAddCategory = new GroupBox();
            btnAddCategory = new Button();
            txtCategoryDesc = new TextBox();
            lblCategoryDesc = new Label();
            cmbCategoryIcon = new ComboBox();
            lblIconType = new Label();
            txtCategoryName = new TextBox();
            lblCategoryName = new Label();
            cmbParentCategory = new ComboBox();
            lblParentCategory = new Label();

            pnlCategoryBooks = new Panel();
            lnkGoToBooks = new LinkLabel();
            lblCategoryBooksCount = new Label();
            lvCategoryBooks = new ListView();
            colCatBookId = new ColumnHeader();
            colCatBookTitle = new ColumnHeader();
            colCatBookAuthor = new ColumnHeader();
            colCatBookCat = new ColumnHeader();
            colCatBookAvail = new ColumnHeader();
            lblCategoryBooksTitle = new Label();

            pnlBody.SuspendLayout();
            pnlTreeCard.SuspendLayout();
            grpAddCategory.SuspendLayout();
            pnlCategoryBooks.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlCategoryBooks);
            pnlBody.Controls.Add(grpAddCategory);
            pnlBody.Controls.Add(pnlTreeCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // pnlTreeCard
            pnlTreeCard.Controls.Add(btnRemoveCategory);
            pnlTreeCard.Controls.Add(btnCollapseAll);
            pnlTreeCard.Controls.Add(btnExpandAll);
            pnlTreeCard.Controls.Add(txtSelectedPath);
            pnlTreeCard.Controls.Add(lblSelectedPath);
            pnlTreeCard.Controls.Add(tvCategories);
            pnlTreeCard.Controls.Add(lblTreeTitle);
            pnlTreeCard.Location = new Point(20, 16);
            pnlTreeCard.Name = "pnlTreeCard";
            pnlTreeCard.Size = new Size(370, 356);
            pnlTreeCard.TabIndex = 0;

            lblTreeTitle.AutoSize = true;
            lblTreeTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTreeTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblTreeTitle.Location = new Point(16, 14);
            lblTreeTitle.Name = "lblTreeTitle";
            lblTreeTitle.Text = "Category Hierarchy (TreeView)";

            tvCategories.Location = new Point(16, 44);
            tvCategories.Name = "tvCategories";
            tvCategories.Size = new Size(338, 212);
            tvCategories.TabIndex = 0;
            tvCategories.AfterSelect += tvCategories_AfterSelect;
            tvCategories.MouseDown += tvCategories_MouseDown;

            lblSelectedPath.AutoSize = true;
            lblSelectedPath.Location = new Point(16, 264);
            lblSelectedPath.Name = "lblSelectedPath";
            lblSelectedPath.Text = "Selected Node Path (Read-Only)";

            txtSelectedPath.Location = new Point(16, 282);
            txtSelectedPath.Name = "txtSelectedPath";
            txtSelectedPath.ReadOnly = true;
            txtSelectedPath.Size = new Size(338, 24);
            txtSelectedPath.TabIndex = 1;

            btnExpandAll.Location = new Point(16, 314);
            btnExpandAll.Name = "btnExpandAll";
            btnExpandAll.Size = new Size(96, 30);
            btnExpandAll.TabIndex = 2;
            btnExpandAll.Text = "Expand All";
            btnExpandAll.Click += btnExpandAll_Click;

            btnCollapseAll.Location = new Point(120, 314);
            btnCollapseAll.Name = "btnCollapseAll";
            btnCollapseAll.Size = new Size(96, 30);
            btnCollapseAll.TabIndex = 3;
            btnCollapseAll.Text = "Collapse All";
            btnCollapseAll.Click += btnCollapseAll_Click;

            btnRemoveCategory.Location = new Point(226, 314);
            btnRemoveCategory.Name = "btnRemoveCategory";
            btnRemoveCategory.Size = new Size(128, 30);
            btnRemoveCategory.TabIndex = 4;
            btnRemoveCategory.Text = "Remove Selected";
            btnRemoveCategory.Click += btnRemoveCategory_Click;

            // grpAddCategory
            grpAddCategory.Controls.Add(btnAddCategory);
            grpAddCategory.Controls.Add(txtCategoryDesc);
            grpAddCategory.Controls.Add(lblCategoryDesc);
            grpAddCategory.Controls.Add(cmbCategoryIcon);
            grpAddCategory.Controls.Add(lblIconType);
            grpAddCategory.Controls.Add(txtCategoryName);
            grpAddCategory.Controls.Add(lblCategoryName);
            grpAddCategory.Controls.Add(cmbParentCategory);
            grpAddCategory.Controls.Add(lblParentCategory);
            grpAddCategory.Location = new Point(20, 384);
            grpAddCategory.Name = "grpAddCategory";
            grpAddCategory.Size = new Size(370, 236);
            grpAddCategory.TabIndex = 1;
            grpAddCategory.TabStop = false;
            grpAddCategory.Text = "Create New Category";

            lblParentCategory.AutoSize = true;
            lblParentCategory.Location = new Point(16, 28);
            lblParentCategory.Name = "lblParentCategory";
            lblParentCategory.Text = "Parent Category";

            cmbParentCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbParentCategory.Location = new Point(16, 48);
            cmbParentCategory.Name = "cmbParentCategory";
            cmbParentCategory.Size = new Size(164, 24);
            cmbParentCategory.TabIndex = 0;

            lblIconType.AutoSize = true;
            lblIconType.Location = new Point(194, 28);
            lblIconType.Name = "lblIconType";
            lblIconType.Text = "Node Icon";

            cmbCategoryIcon.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryIcon.Location = new Point(194, 48);
            cmbCategoryIcon.Name = "cmbCategoryIcon";
            cmbCategoryIcon.Size = new Size(160, 24);
            cmbCategoryIcon.TabIndex = 1;

            lblCategoryName.AutoSize = true;
            lblCategoryName.Location = new Point(16, 82);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Text = "New Category Name *";

            txtCategoryName.Location = new Point(16, 102);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.PlaceholderText = "e.g. Cloud Architecture";
            txtCategoryName.Size = new Size(338, 24);
            txtCategoryName.TabIndex = 2;

            lblCategoryDesc.AutoSize = true;
            lblCategoryDesc.Location = new Point(16, 134);
            lblCategoryDesc.Name = "lblCategoryDesc";
            lblCategoryDesc.Text = "Description (Optional)";

            txtCategoryDesc.Location = new Point(16, 154);
            txtCategoryDesc.Name = "txtCategoryDesc";
            txtCategoryDesc.PlaceholderText = "Short description of subjects covered";
            txtCategoryDesc.Size = new Size(338, 24);
            txtCategoryDesc.TabIndex = 3;

            btnAddCategory.Location = new Point(16, 188);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(338, 36);
            btnAddCategory.TabIndex = 4;
            btnAddCategory.Text = "Add Category to Tree";
            btnAddCategory.Click += btnAddCategory_Click;

            // pnlCategoryBooks
            pnlCategoryBooks.Controls.Add(lnkGoToBooks);
            pnlCategoryBooks.Controls.Add(lblCategoryBooksCount);
            pnlCategoryBooks.Controls.Add(lvCategoryBooks);
            pnlCategoryBooks.Controls.Add(lblCategoryBooksTitle);
            pnlCategoryBooks.Location = new Point(406, 16);
            pnlCategoryBooks.Name = "pnlCategoryBooks";
            pnlCategoryBooks.Size = new Size(564, 604);
            pnlCategoryBooks.TabIndex = 2;

            lblCategoryBooksTitle.AutoSize = true;
            lblCategoryBooksTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCategoryBooksTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblCategoryBooksTitle.Location = new Point(16, 16);
            lblCategoryBooksTitle.Name = "lblCategoryBooksTitle";
            lblCategoryBooksTitle.Text = "Books in Selected Category";

            lnkGoToBooks.AutoSize = true;
            lnkGoToBooks.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkGoToBooks.LinkColor = Color.FromArgb(96, 165, 250);
            lnkGoToBooks.Location = new Point(422, 18);
            lnkGoToBooks.Name = "lnkGoToBooks";
            lnkGoToBooks.TabIndex = 0;
            lnkGoToBooks.TabStop = true;
            lnkGoToBooks.Text = "Manage Books ->";
            lnkGoToBooks.LinkClicked += lnkGoToBooks_LinkClicked;

            lvCategoryBooks.Columns.AddRange(new ColumnHeader[]
            {
                colCatBookId, colCatBookTitle, colCatBookAuthor, colCatBookCat, colCatBookAvail
            });
            lvCategoryBooks.Location = new Point(16, 50);
            lvCategoryBooks.Name = "lvCategoryBooks";
            lvCategoryBooks.Size = new Size(532, 512);
            lvCategoryBooks.TabIndex = 1;
            lvCategoryBooks.UseCompatibleStateImageBehavior = false;
            lvCategoryBooks.View = View.Details;

            colCatBookId.Text = "ID";
            colCatBookId.Width = 82;
            colCatBookTitle.Text = "Title";
            colCatBookTitle.Width = 172;
            colCatBookAuthor.Text = "Author";
            colCatBookAuthor.Width = 114;
            colCatBookCat.Text = "Category";
            colCatBookCat.Width = 110;
            colCatBookAvail.Text = "Avail";
            colCatBookAvail.Width = 64;

            lblCategoryBooksCount.AutoSize = true;
            lblCategoryBooksCount.Font = new Font("Segoe UI", 8.5F);
            lblCategoryBooksCount.ForeColor = Color.FromArgb(148, 163, 184);
            lblCategoryBooksCount.Location = new Point(16, 572);
            lblCategoryBooksCount.Name = "lblCategoryBooksCount";
            lblCategoryBooksCount.Text = "Select any node in the TreeView to filter books.";

            // CategoriesForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "CategoriesForm";
            Text = "Categories Management — Library Management System";
            Load += CategoriesForm_Load;

            pnlBody.ResumeLayout(false);
            pnlTreeCard.ResumeLayout(false);
            pnlTreeCard.PerformLayout();
            grpAddCategory.ResumeLayout(false);
            grpAddCategory.PerformLayout();
            pnlCategoryBooks.ResumeLayout(false);
            pnlCategoryBooks.PerformLayout();
            ResumeLayout(false);
        }
    }
}
