using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class BorrowReturnForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private GroupBox grpBorrow = null!;
        private Label lblSelectMember = null!;
        private ComboBox cmbMember = null!;
        private Label lblMemberNote = null!;
        private Label lblSelectBook = null!;
        private ComboBox cmbBook = null!;
        private Label lblBookAvailability = null!;
        private Label lblPreset = null!;
        private DomainUpDown dudDurationPreset = null!;
        private Label lblDurationDays = null!;
        private NumericUpDown numBorrowDays = null!;
        private Label lblDueDate = null!;
        private TextBox txtDueDate = null!;
        private Button btnIssueLoan = null!;

        private GroupBox grpReturnBox = null!;
        private Label lblSelectedTx = null!;
        private TextBox txtSelectedTx = null!;
        private Label lblOverdueDays = null!;
        private TextBox txtOverdueDays = null!;
        private Label lblCalculatedFine = null!;
        private TextBox txtCalculatedFine = null!;
        private Button btnReturnBook = null!;
        private LinkLabel lnkSendToFineCalc = null!;

        private Panel pnlHistory = null!;
        private Label lblHistoryTitle = null!;
        private CheckBox chkOpenOnly = null!;
        private TextBox txtFilterHistory = null!;
        private ListView lvTransactions = null!;
        private ColumnHeader colTxId = null!;
        private ColumnHeader colTxMember = null!;
        private ColumnHeader colTxBook = null!;
        private ColumnHeader colTxBorrow = null!;
        private ColumnHeader colTxDue = null!;
        private ColumnHeader colTxOverdue = null!;
        private ColumnHeader colTxFine = null!;
        private ColumnHeader colTxStatus = null!;
        private Label lblHistorySummary = null!;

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
            grpBorrow = new GroupBox();
            btnIssueLoan = new Button();
            txtDueDate = new TextBox();
            lblDueDate = new Label();
            numBorrowDays = new NumericUpDown();
            lblDurationDays = new Label();
            dudDurationPreset = new DomainUpDown();
            lblPreset = new Label();
            lblBookAvailability = new Label();
            cmbBook = new ComboBox();
            lblSelectBook = new Label();
            lblMemberNote = new Label();
            cmbMember = new ComboBox();
            lblSelectMember = new Label();

            grpReturnBox = new GroupBox();
            lnkSendToFineCalc = new LinkLabel();
            btnReturnBook = new Button();
            txtCalculatedFine = new TextBox();
            lblCalculatedFine = new Label();
            txtOverdueDays = new TextBox();
            lblOverdueDays = new Label();
            txtSelectedTx = new TextBox();
            lblSelectedTx = new Label();

            pnlHistory = new Panel();
            lblHistorySummary = new Label();
            lvTransactions = new ListView();
            colTxId = new ColumnHeader();
            colTxMember = new ColumnHeader();
            colTxBook = new ColumnHeader();
            colTxBorrow = new ColumnHeader();
            colTxDue = new ColumnHeader();
            colTxOverdue = new ColumnHeader();
            colTxFine = new ColumnHeader();
            colTxStatus = new ColumnHeader();
            txtFilterHistory = new TextBox();
            chkOpenOnly = new CheckBox();
            lblHistoryTitle = new Label();

            pnlBody.SuspendLayout();
            grpBorrow.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numBorrowDays).BeginInit();
            grpReturnBox.SuspendLayout();
            pnlHistory.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlHistory);
            pnlBody.Controls.Add(grpReturnBox);
            pnlBody.Controls.Add(grpBorrow);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // grpBorrow
            grpBorrow.Controls.Add(btnIssueLoan);
            grpBorrow.Controls.Add(txtDueDate);
            grpBorrow.Controls.Add(lblDueDate);
            grpBorrow.Controls.Add(numBorrowDays);
            grpBorrow.Controls.Add(lblDurationDays);
            grpBorrow.Controls.Add(dudDurationPreset);
            grpBorrow.Controls.Add(lblPreset);
            grpBorrow.Controls.Add(lblBookAvailability);
            grpBorrow.Controls.Add(cmbBook);
            grpBorrow.Controls.Add(lblSelectBook);
            grpBorrow.Controls.Add(lblMemberNote);
            grpBorrow.Controls.Add(cmbMember);
            grpBorrow.Controls.Add(lblSelectMember);
            grpBorrow.Location = new Point(20, 16);
            grpBorrow.Name = "grpBorrow";
            grpBorrow.Size = new Size(368, 378);
            grpBorrow.TabIndex = 0;
            grpBorrow.TabStop = false;
            grpBorrow.Text = "Issue New Borrowing Transaction";

            lblSelectMember.AutoSize = true;
            lblSelectMember.Location = new Point(16, 30);
            lblSelectMember.Name = "lblSelectMember";
            lblSelectMember.Text = "Registered Member *";

            cmbMember.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMember.Location = new Point(16, 50);
            cmbMember.Name = "cmbMember";
            cmbMember.Size = new Size(334, 24);
            cmbMember.TabIndex = 0;
            cmbMember.SelectedIndexChanged += cmbMember_SelectedIndexChanged;

            lblMemberNote.AutoSize = true;
            lblMemberNote.Font = new Font("Segoe UI", 8.3F);
            lblMemberNote.ForeColor = Color.FromArgb(148, 163, 184);
            lblMemberNote.Location = new Point(16, 78);
            lblMemberNote.Name = "lblMemberNote";
            lblMemberNote.Text = "Member status: Active";

            lblSelectBook.AutoSize = true;
            lblSelectBook.Location = new Point(16, 106);
            lblSelectBook.Name = "lblSelectBook";
            lblSelectBook.Text = "Book Title *";

            cmbBook.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBook.Location = new Point(16, 126);
            cmbBook.Name = "cmbBook";
            cmbBook.Size = new Size(334, 24);
            cmbBook.TabIndex = 1;
            cmbBook.SelectedIndexChanged += cmbBook_SelectedIndexChanged;

            lblBookAvailability.AutoSize = true;
            lblBookAvailability.Font = new Font("Segoe UI", 8.3F);
            lblBookAvailability.ForeColor = Color.FromArgb(16, 185, 129);
            lblBookAvailability.Location = new Point(16, 154);
            lblBookAvailability.Name = "lblBookAvailability";
            lblBookAvailability.Text = "Copies available: 0";

            lblPreset.AutoSize = true;
            lblPreset.Location = new Point(16, 184);
            lblPreset.Name = "lblPreset";
            lblPreset.Text = "Loan Preset";

            dudDurationPreset.Location = new Point(16, 204);
            dudDurationPreset.Name = "dudDurationPreset";
            dudDurationPreset.ReadOnly = true;
            dudDurationPreset.Size = new Size(200, 24);
            dudDurationPreset.TabIndex = 2;
            dudDurationPreset.SelectedItemChanged += dudDurationPreset_SelectedItemChanged;

            lblDurationDays.AutoSize = true;
            lblDurationDays.Location = new Point(232, 184);
            lblDurationDays.Name = "lblDurationDays";
            lblDurationDays.Text = "Days *";

            numBorrowDays.Location = new Point(232, 204);
            numBorrowDays.Maximum = 60;
            numBorrowDays.Minimum = 1;
            numBorrowDays.Name = "numBorrowDays";
            numBorrowDays.Size = new Size(118, 24);
            numBorrowDays.TabIndex = 3;
            numBorrowDays.Value = 14;
            numBorrowDays.ValueChanged += numBorrowDays_ValueChanged;

            lblDueDate.AutoSize = true;
            lblDueDate.Location = new Point(16, 242);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Text = "Calculated Due Date (Read-Only)";

            txtDueDate.Location = new Point(16, 262);
            txtDueDate.Name = "txtDueDate";
            txtDueDate.ReadOnly = true;
            txtDueDate.Size = new Size(334, 24);
            txtDueDate.TabIndex = 4;

            btnIssueLoan.Location = new Point(16, 310);
            btnIssueLoan.Name = "btnIssueLoan";
            btnIssueLoan.Size = new Size(334, 42);
            btnIssueLoan.TabIndex = 5;
            btnIssueLoan.Text = "Register Borrow Transaction";
            btnIssueLoan.Click += btnIssueLoan_Click;

            // grpReturnBox
            grpReturnBox.Controls.Add(lnkSendToFineCalc);
            grpReturnBox.Controls.Add(btnReturnBook);
            grpReturnBox.Controls.Add(txtCalculatedFine);
            grpReturnBox.Controls.Add(lblCalculatedFine);
            grpReturnBox.Controls.Add(txtOverdueDays);
            grpReturnBox.Controls.Add(lblOverdueDays);
            grpReturnBox.Controls.Add(txtSelectedTx);
            grpReturnBox.Controls.Add(lblSelectedTx);
            grpReturnBox.Location = new Point(20, 408);
            grpReturnBox.Name = "grpReturnBox";
            grpReturnBox.Size = new Size(368, 212);
            grpReturnBox.TabIndex = 1;
            grpReturnBox.TabStop = false;
            grpReturnBox.Text = "Return && Overdue Settlement";

            lblSelectedTx.AutoSize = true;
            lblSelectedTx.Location = new Point(16, 28);
            lblSelectedTx.Name = "lblSelectedTx";
            lblSelectedTx.Text = "Selected Transaction";

            txtSelectedTx.Location = new Point(16, 48);
            txtSelectedTx.Name = "txtSelectedTx";
            txtSelectedTx.ReadOnly = true;
            txtSelectedTx.Size = new Size(334, 24);
            txtSelectedTx.TabIndex = 0;

            lblOverdueDays.AutoSize = true;
            lblOverdueDays.Location = new Point(16, 84);
            lblOverdueDays.Name = "lblOverdueDays";
            lblOverdueDays.Text = "Overdue Days";

            txtOverdueDays.Location = new Point(16, 104);
            txtOverdueDays.Name = "txtOverdueDays";
            txtOverdueDays.ReadOnly = true;
            txtOverdueDays.Size = new Size(156, 24);
            txtOverdueDays.TabIndex = 1;

            lblCalculatedFine.AutoSize = true;
            lblCalculatedFine.Location = new Point(192, 84);
            lblCalculatedFine.Name = "lblCalculatedFine";
            lblCalculatedFine.Text = "Fine ($1.50/day)";

            txtCalculatedFine.Location = new Point(192, 104);
            txtCalculatedFine.Name = "txtCalculatedFine";
            txtCalculatedFine.ReadOnly = true;
            txtCalculatedFine.Size = new Size(158, 24);
            txtCalculatedFine.TabIndex = 2;

            btnReturnBook.Location = new Point(16, 144);
            btnReturnBook.Name = "btnReturnBook";
            btnReturnBook.Size = new Size(204, 38);
            btnReturnBook.TabIndex = 3;
            btnReturnBook.Text = "Record Book Return";
            btnReturnBook.Click += btnReturnBook_Click;

            lnkSendToFineCalc.AutoSize = true;
            lnkSendToFineCalc.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkSendToFineCalc.LinkColor = Color.FromArgb(96, 165, 250);
            lnkSendToFineCalc.Location = new Point(230, 155);
            lnkSendToFineCalc.Name = "lnkSendToFineCalc";
            lnkSendToFineCalc.TabIndex = 4;
            lnkSendToFineCalc.TabStop = true;
            lnkSendToFineCalc.Text = "Fine Calculator ->";
            lnkSendToFineCalc.LinkClicked += lnkSendToFineCalc_LinkClicked;

            // pnlHistory
            pnlHistory.Controls.Add(lblHistorySummary);
            pnlHistory.Controls.Add(lvTransactions);
            pnlHistory.Controls.Add(txtFilterHistory);
            pnlHistory.Controls.Add(chkOpenOnly);
            pnlHistory.Controls.Add(lblHistoryTitle);
            pnlHistory.Location = new Point(404, 16);
            pnlHistory.Name = "pnlHistory";
            pnlHistory.Size = new Size(566, 604);
            pnlHistory.TabIndex = 2;

            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHistoryTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblHistoryTitle.Location = new Point(16, 16);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Text = "Borrowing & Return History";

            txtFilterHistory.Location = new Point(16, 46);
            txtFilterHistory.Name = "txtFilterHistory";
            txtFilterHistory.PlaceholderText = "Filter by member, book, or TX ID...";
            txtFilterHistory.Size = new Size(340, 24);
            txtFilterHistory.TabIndex = 0;
            txtFilterHistory.TextChanged += txtFilterHistory_TextChanged;

            chkOpenOnly.AutoSize = true;
            chkOpenOnly.Location = new Point(372, 48);
            chkOpenOnly.Name = "chkOpenOnly";
            chkOpenOnly.TabIndex = 1;
            chkOpenOnly.Text = "Unreturned Only";
            chkOpenOnly.CheckedChanged += chkOpenOnly_CheckedChanged;

            lvTransactions.Columns.AddRange(new ColumnHeader[]
            {
                colTxId, colTxMember, colTxBook, colTxBorrow, colTxDue, colTxOverdue, colTxFine, colTxStatus
            });
            lvTransactions.Location = new Point(16, 82);
            lvTransactions.Name = "lvTransactions";
            lvTransactions.ShowGroups = true;
            lvTransactions.Size = new Size(534, 482);
            lvTransactions.TabIndex = 2;
            lvTransactions.UseCompatibleStateImageBehavior = false;
            lvTransactions.View = View.Details;
            lvTransactions.SelectedIndexChanged += lvTransactions_SelectedIndexChanged;

            colTxId.Text = "TX ID";
            colTxId.Width = 76;
            colTxMember.Text = "Member";
            colTxMember.Width = 106;
            colTxBook.Text = "Book Title";
            colTxBook.Width = 122;
            colTxBorrow.Text = "Borrowed";
            colTxBorrow.Width = 82;
            colTxDue.Text = "Due";
            colTxDue.Width = 82;
            colTxOverdue.Text = "Late";
            colTxOverdue.Width = 46;
            colTxFine.Text = "Fine";
            colTxFine.Width = 58;
            colTxStatus.Text = "Status";
            colTxStatus.Width = 72;

            lblHistorySummary.AutoSize = true;
            lblHistorySummary.Font = new Font("Segoe UI", 8.5F);
            lblHistorySummary.ForeColor = Color.FromArgb(148, 163, 184);
            lblHistorySummary.Location = new Point(16, 574);
            lblHistorySummary.Name = "lblHistorySummary";
            lblHistorySummary.Text = "0 transactions";

            // BorrowReturnForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "BorrowReturnForm";
            Text = "Borrow & Return — Library Management System";
            Load += BorrowReturnForm_Load;

            pnlBody.ResumeLayout(false);
            grpBorrow.ResumeLayout(false);
            grpBorrow.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numBorrowDays).EndInit();
            grpReturnBox.ResumeLayout(false);
            grpReturnBox.PerformLayout();
            pnlHistory.ResumeLayout(false);
            pnlHistory.PerformLayout();
            ResumeLayout(false);
        }
    }
}
