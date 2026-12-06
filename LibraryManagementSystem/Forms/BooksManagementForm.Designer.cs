using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class BooksManagementForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private GroupBox grpBookDetails = null!;
        private Label lblBookId = null!;
        private TextBox txtBookId = null!;
        private Label lblTitle = null!;
        private TextBox txtTitle = null!;
        private Label lblAuthor = null!;
        private TextBox txtAuthor = null!;
        private PictureBox picBookCover = null!;
        private Button btnBrowseCover = null!;
        private Label lblPublisher = null!;
        private TextBox txtPublisher = null!;
        private Label lblCategory = null!;
        private ComboBox cmbCategory = null!;
        private LinkLabel lnkManageCategories = null!;
        private Label lblEdition = null!;
        private DomainUpDown dudEdition = null!;
        private Label lblPublishYear = null!;
        private NumericUpDown numPublishYear = null!;
        private Label lblTotalCopies = null!;
        private NumericUpDown numTotalCopies = null!;
        private Label lblAvailableCopies = null!;
        private NumericUpDown numAvailableCopies = null!;
        private Label lblCoverPath = null!;
        private TextBox txtCoverPath = null!;
        private Button btnAddBook = null!;
        private Button btnUpdateBook = null!;
        private Button btnDeleteBook = null!;
        private Button btnClearForm = null!;
        private Label lblEditHint = null!;

        private Panel pnlCatalogList = null!;
        private Label lblSearchBooks = null!;
        private TextBox txtSearchBooks = null!;
        private Button btnResetSearch = null!;
        private RadioButton rbDetailsView = null!;
        private RadioButton rbCoverView = null!;
        private ListView lvBooks = null!;
        private ColumnHeader colBookId = null!;
        private ColumnHeader colTitle = null!;
        private ColumnHeader colAuthor = null!;
        private ColumnHeader colCategory = null!;
        private ColumnHeader colCopies = null!;
        private ColumnHeader colStatus = null!;
        private Label lblCatalogSummary = null!;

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
            grpBookDetails = new GroupBox();
            lblEditHint = new Label();
            btnClearForm = new Button();
            btnDeleteBook = new Button();
            btnUpdateBook = new Button();
            btnAddBook = new Button();
            txtCoverPath = new TextBox();
            lblCoverPath = new Label();
            numAvailableCopies = new NumericUpDown();
            lblAvailableCopies = new Label();
            numTotalCopies = new NumericUpDown();
            lblTotalCopies = new Label();
            numPublishYear = new NumericUpDown();
            lblPublishYear = new Label();
            dudEdition = new DomainUpDown();
            lblEdition = new Label();
            lnkManageCategories = new LinkLabel();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            txtPublisher = new TextBox();
            lblPublisher = new Label();
            btnBrowseCover = new Button();
            picBookCover = new PictureBox();
            txtAuthor = new TextBox();
            lblAuthor = new Label();
            txtTitle = new TextBox();
            lblTitle = new Label();
            txtBookId = new TextBox();
            lblBookId = new Label();

            pnlCatalogList = new Panel();
            lblCatalogSummary = new Label();
            lvBooks = new ListView();
            colBookId = new ColumnHeader();
            colTitle = new ColumnHeader();
            colAuthor = new ColumnHeader();
            colCategory = new ColumnHeader();
            colCopies = new ColumnHeader();
            colStatus = new ColumnHeader();
            rbCoverView = new RadioButton();
            rbDetailsView = new RadioButton();
            btnResetSearch = new Button();
            txtSearchBooks = new TextBox();
            lblSearchBooks = new Label();

            pnlBody.SuspendLayout();
            grpBookDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numAvailableCopies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTotalCopies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPublishYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBookCover).BeginInit();
            pnlCatalogList.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlCatalogList);
            pnlBody.Controls.Add(grpBookDetails);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // grpBookDetails
            grpBookDetails.Controls.Add(lblEditHint);
            grpBookDetails.Controls.Add(btnClearForm);
            grpBookDetails.Controls.Add(btnDeleteBook);
            grpBookDetails.Controls.Add(btnUpdateBook);
            grpBookDetails.Controls.Add(btnAddBook);
            grpBookDetails.Controls.Add(txtCoverPath);
            grpBookDetails.Controls.Add(lblCoverPath);
            grpBookDetails.Controls.Add(numAvailableCopies);
            grpBookDetails.Controls.Add(lblAvailableCopies);
            grpBookDetails.Controls.Add(numTotalCopies);
            grpBookDetails.Controls.Add(lblTotalCopies);
            grpBookDetails.Controls.Add(numPublishYear);
            grpBookDetails.Controls.Add(lblPublishYear);
            grpBookDetails.Controls.Add(dudEdition);
            grpBookDetails.Controls.Add(lblEdition);
            grpBookDetails.Controls.Add(lnkManageCategories);
            grpBookDetails.Controls.Add(cmbCategory);
            grpBookDetails.Controls.Add(lblCategory);
            grpBookDetails.Controls.Add(txtPublisher);
            grpBookDetails.Controls.Add(lblPublisher);
            grpBookDetails.Controls.Add(btnBrowseCover);
            grpBookDetails.Controls.Add(picBookCover);
            grpBookDetails.Controls.Add(txtAuthor);
            grpBookDetails.Controls.Add(lblAuthor);
            grpBookDetails.Controls.Add(txtTitle);
            grpBookDetails.Controls.Add(lblTitle);
            grpBookDetails.Controls.Add(txtBookId);
            grpBookDetails.Controls.Add(lblBookId);
            grpBookDetails.Location = new Point(20, 16);
            grpBookDetails.Name = "grpBookDetails";
            grpBookDetails.Size = new Size(392, 604);
            grpBookDetails.TabIndex = 0;
            grpBookDetails.TabStop = false;
            grpBookDetails.Text = "Book Details && Cover";

            // Book ID
            lblBookId.AutoSize = true;
            lblBookId.Location = new Point(16, 28);
            lblBookId.Name = "lblBookId";
            lblBookId.Text = "Book ID *";

            txtBookId.Location = new Point(16, 48);
            txtBookId.Name = "txtBookId";
            txtBookId.PlaceholderText = "e.g. BK-109";
            txtBookId.Size = new Size(236, 24);
            txtBookId.TabIndex = 0;

            // Title
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(16, 80);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Book Title *";

            txtTitle.Location = new Point(16, 100);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Enter full title";
            txtTitle.Size = new Size(236, 24);
            txtTitle.TabIndex = 1;

            // Author
            lblAuthor.AutoSize = true;
            lblAuthor.Location = new Point(16, 132);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Text = "Author *";

            txtAuthor.Location = new Point(16, 152);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.PlaceholderText = "Author full name";
            txtAuthor.Size = new Size(236, 24);
            txtAuthor.TabIndex = 2;

            // Cover PictureBox
            picBookCover.BackColor = Color.FromArgb(20, 29, 47);
            picBookCover.BorderStyle = BorderStyle.FixedSingle;
            picBookCover.Cursor = Cursors.Hand;
            picBookCover.Location = new Point(268, 34);
            picBookCover.Name = "picBookCover";
            picBookCover.Size = new Size(106, 140);
            picBookCover.SizeMode = PictureBoxSizeMode.Zoom;
            picBookCover.TabIndex = 3;
            picBookCover.TabStop = false;
            picBookCover.MouseClick += picBookCover_MouseClick;

            btnBrowseCover.Location = new Point(264, 180);
            btnBrowseCover.Name = "btnBrowseCover";
            btnBrowseCover.Size = new Size(112, 28);
            btnBrowseCover.TabIndex = 4;
            btnBrowseCover.Text = "Browse Cover";
            btnBrowseCover.Click += btnBrowseCover_Click;

            // Publisher
            lblPublisher.AutoSize = true;
            lblPublisher.Location = new Point(16, 186);
            lblPublisher.Name = "lblPublisher";
            lblPublisher.Text = "Publisher *";

            txtPublisher.Location = new Point(16, 206);
            txtPublisher.Name = "txtPublisher";
            txtPublisher.PlaceholderText = "Publisher name";
            txtPublisher.Size = new Size(236, 24);
            txtPublisher.TabIndex = 5;

            // Category
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(16, 240);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Category *";

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(16, 260);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(236, 24);
            cmbCategory.TabIndex = 6;

            lnkManageCategories.AutoSize = true;
            lnkManageCategories.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkManageCategories.LinkColor = Color.FromArgb(96, 165, 250);
            lnkManageCategories.Location = new Point(266, 263);
            lnkManageCategories.Name = "lnkManageCategories";
            lnkManageCategories.TabIndex = 7;
            lnkManageCategories.TabStop = true;
            lnkManageCategories.Text = "Edit Tree ->";
            lnkManageCategories.LinkClicked += lnkManageCategories_LinkClicked;

            // Edition & Year
            lblEdition.AutoSize = true;
            lblEdition.Location = new Point(16, 294);
            lblEdition.Name = "lblEdition";
            lblEdition.Text = "Edition";

            dudEdition.Location = new Point(16, 314);
            dudEdition.Name = "dudEdition";
            dudEdition.ReadOnly = true;
            dudEdition.Size = new Size(172, 24);
            dudEdition.TabIndex = 8;

            lblPublishYear.AutoSize = true;
            lblPublishYear.Location = new Point(204, 294);
            lblPublishYear.Name = "lblPublishYear";
            lblPublishYear.Text = "Publish Year";

            numPublishYear.Location = new Point(204, 314);
            numPublishYear.Maximum = 2030;
            numPublishYear.Minimum = 1800;
            numPublishYear.Name = "numPublishYear";
            numPublishYear.Size = new Size(170, 24);
            numPublishYear.TabIndex = 9;
            numPublishYear.Value = 2024;

            // Quantities
            lblTotalCopies.AutoSize = true;
            lblTotalCopies.Location = new Point(16, 348);
            lblTotalCopies.Name = "lblTotalCopies";
            lblTotalCopies.Text = "Total Quantity *";

            numTotalCopies.Location = new Point(16, 368);
            numTotalCopies.Maximum = 500;
            numTotalCopies.Minimum = 1;
            numTotalCopies.Name = "numTotalCopies";
            numTotalCopies.Size = new Size(172, 24);
            numTotalCopies.TabIndex = 10;
            numTotalCopies.Value = 1;
            numTotalCopies.ValueChanged += numTotalCopies_ValueChanged;

            lblAvailableCopies.AutoSize = true;
            lblAvailableCopies.Location = new Point(204, 348);
            lblAvailableCopies.Name = "lblAvailableCopies";
            lblAvailableCopies.Text = "Available Copies *";

            numAvailableCopies.Location = new Point(204, 368);
            numAvailableCopies.Maximum = 500;
            numAvailableCopies.Minimum = 0;
            numAvailableCopies.Name = "numAvailableCopies";
            numAvailableCopies.Size = new Size(170, 24);
            numAvailableCopies.TabIndex = 11;
            numAvailableCopies.Value = 1;

            // Cover path (ReadOnly)
            lblCoverPath.AutoSize = true;
            lblCoverPath.Location = new Point(16, 402);
            lblCoverPath.Name = "lblCoverPath";
            lblCoverPath.Text = "Cover Image Path (Read-Only)";

            txtCoverPath.Location = new Point(16, 422);
            txtCoverPath.Name = "txtCoverPath";
            txtCoverPath.ReadOnly = true;
            txtCoverPath.Size = new Size(358, 24);
            txtCoverPath.TabIndex = 12;

            // Action Buttons
            btnAddBook.Location = new Point(16, 464);
            btnAddBook.Name = "btnAddBook";
            btnAddBook.Size = new Size(172, 38);
            btnAddBook.TabIndex = 13;
            btnAddBook.Text = "Add New Book";
            btnAddBook.Click += btnAddBook_Click;

            btnUpdateBook.Location = new Point(202, 464);
            btnUpdateBook.Name = "btnUpdateBook";
            btnUpdateBook.Size = new Size(172, 38);
            btnUpdateBook.TabIndex = 14;
            btnUpdateBook.Text = "Save Changes";
            btnUpdateBook.Click += btnUpdateBook_Click;

            btnDeleteBook.Location = new Point(16, 512);
            btnDeleteBook.Name = "btnDeleteBook";
            btnDeleteBook.Size = new Size(172, 38);
            btnDeleteBook.TabIndex = 15;
            btnDeleteBook.Text = "Delete Book";
            btnDeleteBook.Click += btnDeleteBook_Click;

            btnClearForm.Location = new Point(202, 512);
            btnClearForm.Name = "btnClearForm";
            btnClearForm.Size = new Size(172, 38);
            btnClearForm.TabIndex = 16;
            btnClearForm.Text = "Clear / New Entry";
            btnClearForm.Click += btnClearForm_Click;

            lblEditHint.AutoSize = true;
            lblEditHint.Font = new Font("Segoe UI", 8.0F);
            lblEditHint.ForeColor = Color.FromArgb(148, 163, 184);
            lblEditHint.Location = new Point(16, 564);
            lblEditHint.Name = "lblEditHint";
            lblEditHint.Text = "Select any row on the right to edit, or Clear for new.";

            // pnlCatalogList
            pnlCatalogList.Controls.Add(lblCatalogSummary);
            pnlCatalogList.Controls.Add(lvBooks);
            pnlCatalogList.Controls.Add(rbCoverView);
            pnlCatalogList.Controls.Add(rbDetailsView);
            pnlCatalogList.Controls.Add(btnResetSearch);
            pnlCatalogList.Controls.Add(txtSearchBooks);
            pnlCatalogList.Controls.Add(lblSearchBooks);
            pnlCatalogList.Location = new Point(428, 16);
            pnlCatalogList.Name = "pnlCatalogList";
            pnlCatalogList.Size = new Size(542, 604);
            pnlCatalogList.TabIndex = 1;

            lblSearchBooks.AutoSize = true;
            lblSearchBooks.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchBooks.ForeColor = Color.FromArgb(203, 213, 225);
            lblSearchBooks.Location = new Point(16, 16);
            lblSearchBooks.Name = "lblSearchBooks";
            lblSearchBooks.Text = "Search by ID or Title:";

            txtSearchBooks.Location = new Point(16, 38);
            txtSearchBooks.Name = "txtSearchBooks";
            txtSearchBooks.PlaceholderText = "Type Book ID (BK-101) or title...";
            txtSearchBooks.Size = new Size(210, 24);
            txtSearchBooks.TabIndex = 0;
            txtSearchBooks.TextChanged += txtSearchBooks_TextChanged;

            btnResetSearch.Location = new Point(234, 36);
            btnResetSearch.Name = "btnResetSearch";
            btnResetSearch.Size = new Size(72, 28);
            btnResetSearch.TabIndex = 1;
            btnResetSearch.Text = "Reset";
            btnResetSearch.Click += btnResetSearch_Click;

            rbDetailsView.AutoSize = true;
            rbDetailsView.Checked = true;
            rbDetailsView.Location = new Point(320, 40);
            rbDetailsView.Name = "rbDetailsView";
            rbDetailsView.TabIndex = 2;
            rbDetailsView.TabStop = true;
            rbDetailsView.Text = "Details";
            rbDetailsView.CheckedChanged += ViewMode_CheckedChanged;

            rbCoverView.AutoSize = true;
            rbCoverView.Location = new Point(406, 40);
            rbCoverView.Name = "rbCoverView";
            rbCoverView.TabIndex = 3;
            rbCoverView.Text = "Covers";
            rbCoverView.CheckedChanged += ViewMode_CheckedChanged;

            lvBooks.Columns.AddRange(new ColumnHeader[] { colBookId, colTitle, colAuthor, colCategory, colCopies, colStatus });
            lvBooks.Location = new Point(16, 76);
            lvBooks.Name = "lvBooks";
            lvBooks.Size = new Size(510, 486);
            lvBooks.TabIndex = 4;
            lvBooks.UseCompatibleStateImageBehavior = false;
            lvBooks.View = View.Details;
            lvBooks.SelectedIndexChanged += lvBooks_SelectedIndexChanged;
            lvBooks.MouseClick += lvBooks_MouseClick;

            colBookId.Text = "ID";
            colBookId.Width = 84;
            colTitle.Text = "Title";
            colTitle.Width = 148;
            colAuthor.Text = "Author";
            colAuthor.Width = 104;
            colCategory.Text = "Category";
            colCategory.Width = 104;
            colCopies.Text = "Avail";
            colCopies.Width = 54;
            colStatus.Text = "Status";
            colStatus.Width = 76;

            lblCatalogSummary.AutoSize = true;
            lblCatalogSummary.Font = new Font("Segoe UI", 8.5F);
            lblCatalogSummary.ForeColor = Color.FromArgb(148, 163, 184);
            lblCatalogSummary.Location = new Point(16, 572);
            lblCatalogSummary.Name = "lblCatalogSummary";
            lblCatalogSummary.Text = "Showing 0 books";

            // BooksManagementForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "BooksManagementForm";
            Text = "Books Management — Library Management System";
            Load += BooksManagementForm_Load;

            pnlBody.ResumeLayout(false);
            grpBookDetails.ResumeLayout(false);
            grpBookDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numAvailableCopies).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTotalCopies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPublishYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBookCover).EndInit();
            pnlCatalogList.ResumeLayout(false);
            pnlCatalogList.PerformLayout();
            ResumeLayout(false);
        }
    }
}
