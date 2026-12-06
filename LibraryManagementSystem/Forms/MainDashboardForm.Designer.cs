using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class MainDashboardForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private Panel pnlCardTotalBooks = null!;
        private Label lblTotalBooksTitle = null!;
        private Label lblTotalBooksValue = null!;
        private Label lblTotalBooksSub = null!;

        private Panel pnlCardTotalMembers = null!;
        private Label lblTotalMembersTitle = null!;
        private Label lblTotalMembersValue = null!;
        private Label lblTotalMembersSub = null!;

        private Panel pnlCardAvailable = null!;
        private Label lblAvailableTitle = null!;
        private Label lblAvailableValue = null!;
        private Label lblAvailableSub = null!;

        private Panel pnlCardBorrowed = null!;
        private Label lblBorrowedTitle = null!;
        private Label lblBorrowedValue = null!;
        private Label lblBorrowedSub = null!;

        private Panel pnlCardOverdue = null!;
        private Label lblOverdueTitle = null!;
        private Label lblOverdueValue = null!;
        private Label lblOverdueSub = null!;

        private Panel pnlCardFines = null!;
        private Label lblFinesTitle = null!;
        private Label lblFinesValue = null!;
        private Label lblFinesSub = null!;

        private Panel pnlActivitiesCard = null!;
        private Label lblActivitiesHeader = null!;
        private LinkLabel lnkViewOverdue = null!;
        private ListView lvRecentActivities = null!;
        private ColumnHeader colActTime = null!;
        private ColumnHeader colActType = null!;
        private ColumnHeader colActDesc = null!;

        private Panel pnlQuickActionsCard = null!;
        private Label lblQuickHeader = null!;
        private Button btnQuickBooks = null!;
        private Button btnQuickMembers = null!;
        private Button btnQuickBorrow = null!;
        private Button btnQuickCategories = null!;
        private Button btnQuickReports = null!;
        private Button btnQuickCalculator = null!;
        private LinkLabel lnkAboutSystem = null!;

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
            pnlCardTotalBooks = new Panel();
            lblTotalBooksSub = new Label();
            lblTotalBooksValue = new Label();
            lblTotalBooksTitle = new Label();
            pnlCardTotalMembers = new Panel();
            lblTotalMembersSub = new Label();
            lblTotalMembersValue = new Label();
            lblTotalMembersTitle = new Label();
            pnlCardAvailable = new Panel();
            lblAvailableSub = new Label();
            lblAvailableValue = new Label();
            lblAvailableTitle = new Label();
            pnlCardBorrowed = new Panel();
            lblBorrowedSub = new Label();
            lblBorrowedValue = new Label();
            lblBorrowedTitle = new Label();
            pnlCardOverdue = new Panel();
            lblOverdueSub = new Label();
            lblOverdueValue = new Label();
            lblOverdueTitle = new Label();
            pnlCardFines = new Panel();
            lblFinesSub = new Label();
            lblFinesValue = new Label();
            lblFinesTitle = new Label();
            pnlActivitiesCard = new Panel();
            lvRecentActivities = new ListView();
            colActTime = new ColumnHeader();
            colActType = new ColumnHeader();
            colActDesc = new ColumnHeader();
            lnkViewOverdue = new LinkLabel();
            lblActivitiesHeader = new Label();
            pnlQuickActionsCard = new Panel();
            lnkAboutSystem = new LinkLabel();
            btnQuickCalculator = new Button();
            btnQuickReports = new Button();
            btnQuickCategories = new Button();
            btnQuickBorrow = new Button();
            btnQuickMembers = new Button();
            btnQuickBooks = new Button();
            lblQuickHeader = new Label();

            pnlBody.SuspendLayout();
            pnlCardTotalBooks.SuspendLayout();
            pnlCardTotalMembers.SuspendLayout();
            pnlCardAvailable.SuspendLayout();
            pnlCardBorrowed.SuspendLayout();
            pnlCardOverdue.SuspendLayout();
            pnlCardFines.SuspendLayout();
            pnlActivitiesCard.SuspendLayout();
            pnlQuickActionsCard.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlQuickActionsCard);
            pnlBody.Controls.Add(pnlActivitiesCard);
            pnlBody.Controls.Add(pnlCardFines);
            pnlBody.Controls.Add(pnlCardOverdue);
            pnlBody.Controls.Add(pnlCardBorrowed);
            pnlBody.Controls.Add(pnlCardAvailable);
            pnlBody.Controls.Add(pnlCardTotalMembers);
            pnlBody.Controls.Add(pnlCardTotalBooks);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // Card 1: Total Books
            pnlCardTotalBooks.Controls.Add(lblTotalBooksSub);
            pnlCardTotalBooks.Controls.Add(lblTotalBooksValue);
            pnlCardTotalBooks.Controls.Add(lblTotalBooksTitle);
            pnlCardTotalBooks.Location = new Point(24, 18);
            pnlCardTotalBooks.Name = "pnlCardTotalBooks";
            pnlCardTotalBooks.Size = new Size(304, 108);
            pnlCardTotalBooks.TabIndex = 0;

            lblTotalBooksTitle.AutoSize = true;
            lblTotalBooksTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalBooksTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblTotalBooksTitle.Location = new Point(18, 14);
            lblTotalBooksTitle.Name = "lblTotalBooksTitle";
            lblTotalBooksTitle.Text = "TOTAL BOOKS";

            lblTotalBooksValue.AutoSize = true;
            lblTotalBooksValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalBooksValue.ForeColor = Color.FromArgb(248, 250, 252);
            lblTotalBooksValue.Location = new Point(16, 36);
            lblTotalBooksValue.Name = "lblTotalBooksValue";
            lblTotalBooksValue.Text = "0";

            lblTotalBooksSub.AutoSize = true;
            lblTotalBooksSub.Font = new Font("Segoe UI", 8.5F);
            lblTotalBooksSub.ForeColor = Color.FromArgb(96, 165, 250);
            lblTotalBooksSub.Location = new Point(18, 82);
            lblTotalBooksSub.Name = "lblTotalBooksSub";
            lblTotalBooksSub.Text = "0 unique catalog titles";

            // Card 2: Total Members
            pnlCardTotalMembers.Controls.Add(lblTotalMembersSub);
            pnlCardTotalMembers.Controls.Add(lblTotalMembersValue);
            pnlCardTotalMembers.Controls.Add(lblTotalMembersTitle);
            pnlCardTotalMembers.Location = new Point(343, 18);
            pnlCardTotalMembers.Name = "pnlCardTotalMembers";
            pnlCardTotalMembers.Size = new Size(304, 108);
            pnlCardTotalMembers.TabIndex = 1;

            lblTotalMembersTitle.AutoSize = true;
            lblTotalMembersTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblTotalMembersTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblTotalMembersTitle.Location = new Point(18, 14);
            lblTotalMembersTitle.Name = "lblTotalMembersTitle";
            lblTotalMembersTitle.Text = "TOTAL MEMBERS";

            lblTotalMembersValue.AutoSize = true;
            lblTotalMembersValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalMembersValue.ForeColor = Color.FromArgb(248, 250, 252);
            lblTotalMembersValue.Location = new Point(16, 36);
            lblTotalMembersValue.Name = "lblTotalMembersValue";
            lblTotalMembersValue.Text = "0";

            lblTotalMembersSub.AutoSize = true;
            lblTotalMembersSub.Font = new Font("Segoe UI", 8.5F);
            lblTotalMembersSub.ForeColor = Color.FromArgb(34, 211, 238);
            lblTotalMembersSub.Location = new Point(18, 82);
            lblTotalMembersSub.Name = "lblTotalMembersSub";
            lblTotalMembersSub.Text = "0 active memberships";

            // Card 3: Available Books
            pnlCardAvailable.Controls.Add(lblAvailableSub);
            pnlCardAvailable.Controls.Add(lblAvailableValue);
            pnlCardAvailable.Controls.Add(lblAvailableTitle);
            pnlCardAvailable.Location = new Point(662, 18);
            pnlCardAvailable.Name = "pnlCardAvailable";
            pnlCardAvailable.Size = new Size(304, 108);
            pnlCardAvailable.TabIndex = 2;

            lblAvailableTitle.AutoSize = true;
            lblAvailableTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblAvailableTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblAvailableTitle.Location = new Point(18, 14);
            lblAvailableTitle.Name = "lblAvailableTitle";
            lblAvailableTitle.Text = "AVAILABLE BOOKS";

            lblAvailableValue.AutoSize = true;
            lblAvailableValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblAvailableValue.ForeColor = Color.FromArgb(16, 185, 129);
            lblAvailableValue.Location = new Point(16, 36);
            lblAvailableValue.Name = "lblAvailableValue";
            lblAvailableValue.Text = "0";

            lblAvailableSub.AutoSize = true;
            lblAvailableSub.Font = new Font("Segoe UI", 8.5F);
            lblAvailableSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblAvailableSub.Location = new Point(18, 82);
            lblAvailableSub.Name = "lblAvailableSub";
            lblAvailableSub.Text = "Ready on shelves for borrowing";

            // Card 4: Borrowed Books
            pnlCardBorrowed.Controls.Add(lblBorrowedSub);
            pnlCardBorrowed.Controls.Add(lblBorrowedValue);
            pnlCardBorrowed.Controls.Add(lblBorrowedTitle);
            pnlCardBorrowed.Location = new Point(24, 140);
            pnlCardBorrowed.Name = "pnlCardBorrowed";
            pnlCardBorrowed.Size = new Size(304, 108);
            pnlCardBorrowed.TabIndex = 3;

            lblBorrowedTitle.AutoSize = true;
            lblBorrowedTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblBorrowedTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblBorrowedTitle.Location = new Point(18, 14);
            lblBorrowedTitle.Name = "lblBorrowedTitle";
            lblBorrowedTitle.Text = "BORROWED BOOKS";

            lblBorrowedValue.AutoSize = true;
            lblBorrowedValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblBorrowedValue.ForeColor = Color.FromArgb(245, 158, 11);
            lblBorrowedValue.Location = new Point(16, 36);
            lblBorrowedValue.Name = "lblBorrowedValue";
            lblBorrowedValue.Text = "0";

            lblBorrowedSub.AutoSize = true;
            lblBorrowedSub.Font = new Font("Segoe UI", 8.5F);
            lblBorrowedSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblBorrowedSub.Location = new Point(18, 82);
            lblBorrowedSub.Name = "lblBorrowedSub";
            lblBorrowedSub.Text = "Currently checked out";

            // Card 5: Overdue Books
            pnlCardOverdue.Controls.Add(lblOverdueSub);
            pnlCardOverdue.Controls.Add(lblOverdueValue);
            pnlCardOverdue.Controls.Add(lblOverdueTitle);
            pnlCardOverdue.Location = new Point(343, 140);
            pnlCardOverdue.Name = "pnlCardOverdue";
            pnlCardOverdue.Size = new Size(304, 108);
            pnlCardOverdue.TabIndex = 4;

            lblOverdueTitle.AutoSize = true;
            lblOverdueTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOverdueTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblOverdueTitle.Location = new Point(18, 14);
            lblOverdueTitle.Name = "lblOverdueTitle";
            lblOverdueTitle.Text = "OVERDUE BOOKS";

            lblOverdueValue.AutoSize = true;
            lblOverdueValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblOverdueValue.ForeColor = Color.FromArgb(239, 68, 68);
            lblOverdueValue.Location = new Point(16, 36);
            lblOverdueValue.Name = "lblOverdueValue";
            lblOverdueValue.Text = "0";

            lblOverdueSub.AutoSize = true;
            lblOverdueSub.Font = new Font("Segoe UI", 8.5F);
            lblOverdueSub.ForeColor = Color.FromArgb(248, 113, 113);
            lblOverdueSub.Location = new Point(18, 82);
            lblOverdueSub.Name = "lblOverdueSub";
            lblOverdueSub.Text = "Click card to inspect overdue loans";

            // Card 6: Outstanding Fines
            pnlCardFines.Controls.Add(lblFinesSub);
            pnlCardFines.Controls.Add(lblFinesValue);
            pnlCardFines.Controls.Add(lblFinesTitle);
            pnlCardFines.Location = new Point(662, 140);
            pnlCardFines.Name = "pnlCardFines";
            pnlCardFines.Size = new Size(304, 108);
            pnlCardFines.TabIndex = 5;

            lblFinesTitle.AutoSize = true;
            lblFinesTitle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblFinesTitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblFinesTitle.Location = new Point(18, 14);
            lblFinesTitle.Name = "lblFinesTitle";
            lblFinesTitle.Text = "OUTSTANDING FINES";

            lblFinesValue.AutoSize = true;
            lblFinesValue.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblFinesValue.ForeColor = Color.FromArgb(248, 250, 252);
            lblFinesValue.Location = new Point(16, 36);
            lblFinesValue.Name = "lblFinesValue";
            lblFinesValue.Text = "$0.00";

            lblFinesSub.AutoSize = true;
            lblFinesSub.Font = new Font("Segoe UI", 8.5F);
            lblFinesSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblFinesSub.Location = new Point(18, 82);
            lblFinesSub.Name = "lblFinesSub";
            lblFinesSub.Text = "Click card to open Fine Calculator";

            // Recent Activities Card
            pnlActivitiesCard.Controls.Add(lvRecentActivities);
            pnlActivitiesCard.Controls.Add(lnkViewOverdue);
            pnlActivitiesCard.Controls.Add(lblActivitiesHeader);
            pnlActivitiesCard.Location = new Point(24, 266);
            pnlActivitiesCard.Name = "pnlActivitiesCard";
            pnlActivitiesCard.Size = new Size(590, 354);
            pnlActivitiesCard.TabIndex = 6;

            lblActivitiesHeader.AutoSize = true;
            lblActivitiesHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblActivitiesHeader.ForeColor = Color.FromArgb(248, 250, 252);
            lblActivitiesHeader.Location = new Point(18, 16);
            lblActivitiesHeader.Name = "lblActivitiesHeader";
            lblActivitiesHeader.Text = "Recent Library Activities";

            lnkViewOverdue.AutoSize = true;
            lnkViewOverdue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkViewOverdue.LinkColor = Color.FromArgb(96, 165, 250);
            lnkViewOverdue.Location = new Point(432, 18);
            lnkViewOverdue.Name = "lnkViewOverdue";
            lnkViewOverdue.TabIndex = 1;
            lnkViewOverdue.TabStop = true;
            lnkViewOverdue.Text = "View Overdue Report ->";
            lnkViewOverdue.LinkClicked += lnkViewOverdue_LinkClicked;

            lvRecentActivities.Columns.AddRange(new ColumnHeader[] { colActTime, colActType, colActDesc });
            lvRecentActivities.Location = new Point(18, 50);
            lvRecentActivities.Name = "lvRecentActivities";
            lvRecentActivities.Size = new Size(554, 286);
            lvRecentActivities.TabIndex = 2;
            lvRecentActivities.UseCompatibleStateImageBehavior = false;
            lvRecentActivities.View = View.Details;
            lvRecentActivities.MouseClick += lvRecentActivities_MouseClick;

            colActTime.Text = "Time";
            colActTime.Width = 90;
            colActType.Text = "Event";
            colActType.Width = 115;
            colActDesc.Text = "Activity Details";
            colActDesc.Width = 340;

            // Quick Actions Card
            pnlQuickActionsCard.Controls.Add(lnkAboutSystem);
            pnlQuickActionsCard.Controls.Add(btnQuickCalculator);
            pnlQuickActionsCard.Controls.Add(btnQuickReports);
            pnlQuickActionsCard.Controls.Add(btnQuickCategories);
            pnlQuickActionsCard.Controls.Add(btnQuickBorrow);
            pnlQuickActionsCard.Controls.Add(btnQuickMembers);
            pnlQuickActionsCard.Controls.Add(btnQuickBooks);
            pnlQuickActionsCard.Controls.Add(lblQuickHeader);
            pnlQuickActionsCard.Location = new Point(630, 266);
            pnlQuickActionsCard.Name = "pnlQuickActionsCard";
            pnlQuickActionsCard.Size = new Size(336, 354);
            pnlQuickActionsCard.TabIndex = 7;

            lblQuickHeader.AutoSize = true;
            lblQuickHeader.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblQuickHeader.ForeColor = Color.FromArgb(248, 250, 252);
            lblQuickHeader.Location = new Point(18, 16);
            lblQuickHeader.Name = "lblQuickHeader";
            lblQuickHeader.Text = "Quick Navigation";

            btnQuickBooks.Location = new Point(18, 52);
            btnQuickBooks.Name = "btnQuickBooks";
            btnQuickBooks.Size = new Size(300, 38);
            btnQuickBooks.TabIndex = 0;
            btnQuickBooks.Text = "Manage Books Catalog";
            btnQuickBooks.Click += btnQuickBooks_Click;

            btnQuickMembers.Location = new Point(18, 98);
            btnQuickMembers.Name = "btnQuickMembers";
            btnQuickMembers.Size = new Size(300, 38);
            btnQuickMembers.TabIndex = 1;
            btnQuickMembers.Text = "Register & Manage Members";
            btnQuickMembers.Click += btnQuickMembers_Click;

            btnQuickBorrow.Location = new Point(18, 144);
            btnQuickBorrow.Name = "btnQuickBorrow";
            btnQuickBorrow.Size = new Size(300, 38);
            btnQuickBorrow.TabIndex = 2;
            btnQuickBorrow.Text = "Borrow & Return Desk";
            btnQuickBorrow.Click += btnQuickBorrow_Click;

            btnQuickCategories.Location = new Point(18, 190);
            btnQuickCategories.Name = "btnQuickCategories";
            btnQuickCategories.Size = new Size(300, 38);
            btnQuickCategories.TabIndex = 3;
            btnQuickCategories.Text = "Browse Category Tree";
            btnQuickCategories.Click += btnQuickCategories_Click;

            btnQuickReports.Location = new Point(18, 236);
            btnQuickReports.Name = "btnQuickReports";
            btnQuickReports.Size = new Size(300, 38);
            btnQuickReports.TabIndex = 4;
            btnQuickReports.Text = "Generate Library Reports";
            btnQuickReports.Click += btnQuickReports_Click;

            btnQuickCalculator.Location = new Point(18, 282);
            btnQuickCalculator.Name = "btnQuickCalculator";
            btnQuickCalculator.Size = new Size(300, 38);
            btnQuickCalculator.TabIndex = 5;
            btnQuickCalculator.Text = "Fine Calculator";
            btnQuickCalculator.Click += btnQuickCalculator_Click;

            lnkAboutSystem.AutoSize = true;
            lnkAboutSystem.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkAboutSystem.LinkColor = Color.FromArgb(96, 165, 250);
            lnkAboutSystem.Location = new Point(18, 328);
            lnkAboutSystem.Name = "lnkAboutSystem";
            lnkAboutSystem.TabIndex = 6;
            lnkAboutSystem.TabStop = true;
            lnkAboutSystem.Text = "System Architecture & Course Mapping ->";
            lnkAboutSystem.LinkClicked += lnkAboutSystem_LinkClicked;

            // MainDashboardForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "MainDashboardForm";
            Text = "Dashboard — Library Management System";
            Load += MainDashboardForm_Load;

            pnlBody.ResumeLayout(false);
            pnlCardTotalBooks.ResumeLayout(false);
            pnlCardTotalBooks.PerformLayout();
            pnlCardTotalMembers.ResumeLayout(false);
            pnlCardTotalMembers.PerformLayout();
            pnlCardAvailable.ResumeLayout(false);
            pnlCardAvailable.PerformLayout();
            pnlCardBorrowed.ResumeLayout(false);
            pnlCardBorrowed.PerformLayout();
            pnlCardOverdue.ResumeLayout(false);
            pnlCardOverdue.PerformLayout();
            pnlCardFines.ResumeLayout(false);
            pnlCardFines.PerformLayout();
            pnlActivitiesCard.ResumeLayout(false);
            pnlActivitiesCard.PerformLayout();
            pnlQuickActionsCard.ResumeLayout(false);
            pnlQuickActionsCard.PerformLayout();
            ResumeLayout(false);
        }
    }
}
