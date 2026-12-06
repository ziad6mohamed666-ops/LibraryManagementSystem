using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class ReportsForm : BaseLibraryForm
    {
        private ImageList? _statusImages;

        public ReportsForm()
            : base(NavPage.Reports, "Reports & Analytics", "Structured ListView reports with Details view and grouping")
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.ApplyRoundedCard(pnlToolbar);
            ThemeHelper.ApplyRoundedCard(pnlReportSurface);
            ThemeHelper.StyleComboBox(cmbReportType);
            ThemeHelper.StyleDomainUpDown(dudSortOrder);
            ThemeHelper.StyleCheckBox(chkGroupByCategory);
            ThemeHelper.StyleButton(btnRefreshReport, ButtonVariant.Primary);
            ThemeHelper.ApplyDarkListView(lvReports);

            _statusImages = AssetHelper.CreateReportStatusImageList();
            lvReports.SmallImageList = _statusImages;

            cmbReportType.Items.Clear();
            cmbReportType.Items.AddRange(new object[]
            {
                "All Books Report",
                "Available Books Report",
                "Borrowed Books Report",
                "Members Report",
                "Overdue Transactions Report",
                "Fine Summary"
            });
            cmbReportType.SelectedIndex = 0;

            dudSortOrder.Items.Clear();
            dudSortOrder.Items.AddRange(new[]
            {
                "Default Order",
                "Ascending (A-Z)",
                "Descending (Z-A)"
            });
            dudSortOrder.SelectedIndex = 0;

            RefreshView();
        }

        public override void RefreshView()
        {
            GenerateSelectedReport();
        }

        private void GenerateSelectedReport()
        {
            if (cmbReportType.SelectedItem == null) return;
            string reportName = cmbReportType.SelectedItem.ToString()!;
            lblReportHeading.Text = reportName;

            lvReports.BeginUpdate();
            lvReports.Items.Clear();
            lvReports.Groups.Clear();
            lvReports.Columns.Clear();
            lvReports.ShowGroups = chkGroupByCategory.Checked;

            switch (reportName)
            {
                case "All Books Report":
                    BuildBooksReport(onlyAvailable: false);
                    break;
                case "Available Books Report":
                    BuildBooksReport(onlyAvailable: true);
                    break;
                case "Borrowed Books Report":
                    BuildBorrowedBooksReport();
                    break;
                case "Members Report":
                    BuildMembersReport();
                    break;
                case "Overdue Transactions Report":
                    BuildOverdueReport();
                    break;
                case "Fine Summary":
                    BuildFineSummaryReport();
                    break;
            }

            ThemeHelper.AutoFitListViewColumns(lvReports);
            lvReports.EndUpdate();
        }

        private IEnumerable<T> ApplySort<T>(IEnumerable<T> source, Func<T, string> keySelector)
        {
            return dudSortOrder.SelectedIndex switch
            {
                1 => source.OrderBy(keySelector),
                2 => source.OrderByDescending(keySelector),
                _ => source
            };
        }

        private ListViewGroup GetOrCreateGroup(Dictionary<string, ListViewGroup> map, string name)
        {
            if (!map.TryGetValue(name, out ListViewGroup? grp))
            {
                grp = new ListViewGroup(name, HorizontalAlignment.Left);
                lvReports.Groups.Add(grp);
                map[name] = grp;
            }
            return grp;
        }

        private void BuildBooksReport(bool onlyAvailable)
        {
            lvReports.Columns.Add("Book ID", 90);
            lvReports.Columns.Add("Title", 220);
            lvReports.Columns.Add("Author", 160);
            lvReports.Columns.Add("Publisher", 150);
            lvReports.Columns.Add("Category", 145);
            lvReports.Columns.Add("Stock (Avail/Total)", 120);
            lvReports.Columns.Add("Status", 95);

            var books = ApplySort(
                LibraryStore.Books.Where(b => !onlyAvailable || b.AvailableCopies > 0),
                b => b.Title).ToList();

            var groups = new Dictionary<string, ListViewGroup>();
            foreach (Book b in books)
            {
                string iconKey = b.Status switch
                {
                    BookStatus.Available => "ok",
                    BookStatus.Limited => "warn",
                    _ => "danger"
                };

                var item = new ListViewItem(b.BookId)
                {
                    ImageKey = iconKey,
                    Group = GetOrCreateGroup(groups, b.Category)
                };
                item.SubItems.Add(b.Title);
                item.SubItems.Add(b.Author);
                item.SubItems.Add(b.Publisher);
                item.SubItems.Add(b.Category);
                item.SubItems.Add($"{b.AvailableCopies} / {b.TotalCopies}");
                item.SubItems.Add(b.Status.ToString());
                lvReports.Items.Add(item);
            }

            lblReportSummary.Text = onlyAvailable
                ? $"Available Books Report: {books.Count} titles, {books.Sum(b => b.AvailableCopies)} copies currently available."
                : $"All Books Report: {books.Count} catalog titles, {books.Sum(b => b.TotalCopies)} total copies.";
        }

        private void BuildBorrowedBooksReport()
        {
            lvReports.Columns.Add("TX ID", 85);
            lvReports.Columns.Add("Book ID", 85);
            lvReports.Columns.Add("Book Title", 210);
            lvReports.Columns.Add("Borrower", 160);
            lvReports.Columns.Add("Borrow Date", 105);
            lvReports.Columns.Add("Due Date", 105);
            lvReports.Columns.Add("Status", 95);

            var activeLoans = ApplySort(
                LibraryStore.Transactions.Where(t => !t.IsReturned),
                t => t.BookTitle).ToList();

            var groups = new Dictionary<string, ListViewGroup>();
            foreach (BorrowTransaction tx in activeLoans)
            {
                bool overdue = tx.Status == TransactionStatus.Overdue;
                var item = new ListViewItem(tx.TransactionId)
                {
                    ImageKey = overdue ? "danger" : "info",
                    Group = GetOrCreateGroup(groups, overdue ? "Overdue Borrowed Books" : "On-Time Borrowed Books")
                };
                item.SubItems.Add(tx.BookId);
                item.SubItems.Add(tx.BookTitle);
                item.SubItems.Add(tx.MemberName);
                item.SubItems.Add(tx.BorrowDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add(tx.DueDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add(tx.Status.ToString());
                lvReports.Items.Add(item);
            }

            lblReportSummary.Text = $"Borrowed Books Report: {activeLoans.Count} active borrowed copy(ies) ({activeLoans.Count(t => t.Status == TransactionStatus.Overdue)} overdue).";
        }

        private void BuildMembersReport()
        {
            lvReports.Columns.Add("Member ID", 95);
            lvReports.Columns.Add("Full Name", 175);
            lvReports.Columns.Add("Phone", 115);
            lvReports.Columns.Add("Email", 205);
            lvReports.Columns.Add("Membership Type", 120);
            lvReports.Columns.Add("Active Loans", 95);
            lvReports.Columns.Add("Status", 95);

            var members = ApplySort(LibraryStore.Members, m => m.FullName).ToList();
            var groups = new Dictionary<string, ListViewGroup>();

            foreach (Member m in members)
            {
                int openLoans = LibraryStore.Transactions.Count(t => !t.IsReturned && t.MemberId == m.MemberId);
                var item = new ListViewItem(m.MemberId)
                {
                    ImageKey = m.IsActive ? "ok" : "danger",
                    Group = GetOrCreateGroup(groups, $"{m.MembershipType} Tier")
                };
                item.SubItems.Add(m.FullName);
                item.SubItems.Add(m.PhoneNumber);
                item.SubItems.Add(m.Email);
                item.SubItems.Add(m.MembershipType.ToString());
                item.SubItems.Add(openLoans.ToString());
                item.SubItems.Add(m.RegistrationStatusText);
                lvReports.Items.Add(item);
            }

            lblReportSummary.Text = $"Members Report: {members.Count} total members ({members.Count(m => m.IsActive)} active, {members.Count(m => !m.IsActive)} suspended).";
        }

        private void BuildOverdueReport()
        {
            lvReports.Columns.Add("TX ID", 85);
            lvReports.Columns.Add("Member", 160);
            lvReports.Columns.Add("Book Title", 210);
            lvReports.Columns.Add("Due Date", 105);
            lvReports.Columns.Add("Days Overdue", 105);
            lvReports.Columns.Add("Daily Rate", 90);
            lvReports.Columns.Add("Accrued Fine", 115);

            var overdueList = ApplySort(
                LibraryStore.Transactions.Where(t => t.Status == TransactionStatus.Overdue),
                t => t.MemberName).ToList();

            var groups = new Dictionary<string, ListViewGroup>();
            foreach (BorrowTransaction tx in overdueList)
            {
                string tier = tx.OverdueDays >= 7 ? "Critical Overdue (7+ Days)" : "Recent Overdue (1-6 Days)";
                var item = new ListViewItem(tx.TransactionId)
                {
                    ImageKey = tx.OverdueDays >= 7 ? "danger" : "warn",
                    Group = GetOrCreateGroup(groups, tier)
                };
                item.SubItems.Add(tx.MemberName);
                item.SubItems.Add(tx.BookTitle);
                item.SubItems.Add(tx.DueDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add($"{tx.OverdueDays} days");
                item.SubItems.Add($"${tx.DailyFineRate:0.00}");
                item.SubItems.Add($"${tx.CalculatedFine:0.00}");
                lvReports.Items.Add(item);
            }

            decimal totalOverdueFine = overdueList.Sum(t => t.CalculatedFine);
            lblReportSummary.Text = $"Overdue Transactions Report: {overdueList.Count} overdue loan(s) totaling ${totalOverdueFine:0.00} in unpaid fines.";
        }

        private void BuildFineSummaryReport()
        {
            lvReports.Columns.Add("TX ID", 85);
            lvReports.Columns.Add("Member", 165);
            lvReports.Columns.Add("Book Title", 200);
            lvReports.Columns.Add("Overdue Days", 105);
            lvReports.Columns.Add("Fine Amount", 105);
            lvReports.Columns.Add("Settlement State", 130);
            lvReports.Columns.Add("Status", 95);

            var fineRows = ApplySort(
                LibraryStore.Transactions.Where(t => t.OverdueDays > 0 || t.FinePaid > 0),
                t => t.MemberName).ToList();

            var groups = new Dictionary<string, ListViewGroup>();
            foreach (BorrowTransaction tx in fineRows)
            {
                string state = tx.IsReturned ? "Collected on Return" : "Outstanding Balance";
                var item = new ListViewItem(tx.TransactionId)
                {
                    ImageKey = tx.IsReturned ? "ok" : "danger",
                    Group = GetOrCreateGroup(groups, state)
                };
                item.SubItems.Add(tx.MemberName);
                item.SubItems.Add(tx.BookTitle);
                item.SubItems.Add($"{tx.OverdueDays} days");
                item.SubItems.Add($"${tx.CalculatedFine:0.00}");
                item.SubItems.Add(state);
                item.SubItems.Add(tx.Status.ToString());
                lvReports.Items.Add(item);
            }

            decimal outstanding = fineRows.Where(t => !t.IsReturned).Sum(t => t.CalculatedFine);
            decimal collected = fineRows.Where(t => t.IsReturned).Sum(t => t.FinePaid);
            lblReportSummary.Text = $"Fine Summary: Outstanding Fines = ${outstanding:0.00}  |  Collected Fines = ${collected:0.00}  |  Combined = ${outstanding + collected:0.00}";
        }

        private void cmbReportType_SelectedIndexChanged(object? sender, EventArgs e) => GenerateSelectedReport();
        private void dudSortOrder_SelectedItemChanged(object? sender, EventArgs e) => GenerateSelectedReport();
        private void chkGroupByCategory_CheckedChanged(object? sender, EventArgs e) => GenerateSelectedReport();
        private void btnRefreshReport_Click(object? sender, EventArgs e) => GenerateSelectedReport();
        private void lnkFineCalc_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => NavigationHelper.NavigateTo(NavPage.FineCalculator, this);
    }
}
