using System;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class MainDashboardForm : BaseLibraryForm
    {
        public MainDashboardForm()
            : base(NavPage.Dashboard, "Executive Dashboard", "Live overview of library catalog, circulation, and fines")
        {
            InitializeComponent();
            NavigationHelper.RegisterDashboard(this);
        }

        private void MainDashboardForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            // Style KPI and content cards with semantic accent strips
            ThemeHelper.ApplyRoundedCard(pnlCardTotalBooks, ThemeHelper.AccentBlue);
            ThemeHelper.ApplyRoundedCard(pnlCardTotalMembers, ThemeHelper.InfoCyan);
            ThemeHelper.ApplyRoundedCard(pnlCardAvailable, ThemeHelper.SuccessGreen);
            ThemeHelper.ApplyRoundedCard(pnlCardBorrowed, ThemeHelper.WarningAmber);
            ThemeHelper.ApplyRoundedCard(pnlCardOverdue, ThemeHelper.DangerRed);
            ThemeHelper.ApplyRoundedCard(pnlCardFines, ThemeHelper.DangerRed);
            ThemeHelper.ApplyRoundedCard(pnlActivitiesCard);
            ThemeHelper.ApplyRoundedCard(pnlQuickActionsCard);

            // Style Quick Navigation buttons
            ThemeHelper.StyleButton(btnQuickBooks, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btnQuickMembers, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnQuickBorrow, ButtonVariant.Success);
            ThemeHelper.StyleButton(btnQuickCategories, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnQuickReports, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnQuickCalculator, ButtonVariant.Warning);

            ThemeHelper.ApplyDarkListView(lvRecentActivities);

            // Interactive cards via MouseClick (Section 4)
            pnlCardOverdue.Cursor = Cursors.Hand;
            pnlCardOverdue.MouseClick += (s, args) => NavigationHelper.NavigateTo(NavPage.Reports, this);
            pnlCardFines.Cursor = Cursors.Hand;
            pnlCardFines.MouseClick += (s, args) => NavigationHelper.NavigateTo(NavPage.FineCalculator, this);

            // Section 4: Attach MULTIPLE event handlers to the same delegate event
            LibraryStore.DataChanged -= UpdateDashboardKpiCards;
            LibraryStore.DataChanged -= UpdateRecentActivitiesFeed;
            LibraryStore.DataChanged += UpdateDashboardKpiCards;
            LibraryStore.DataChanged += UpdateRecentActivitiesFeed;

            RefreshView();
        }

        public override void RefreshView()
        {
            UpdateDashboardKpiCards("Refresh", "Dashboard view refreshed");
            UpdateRecentActivitiesFeed("Refresh", "Activities refreshed");
        }

        private void UpdateDashboardKpiCards(string sourceArea, string summaryMessage)
        {
            if (IsDisposed) return;

            DashboardStats stats = LibraryStore.GetDashboardStats();
            lblTotalBooksValue.Text = stats.TotalBooks.ToString();
            lblTotalBooksSub.Text = $"{stats.UniqueTitles} unique catalog titles";

            lblTotalMembersValue.Text = stats.TotalMembers.ToString();
            lblTotalMembersSub.Text = $"{stats.ActiveMembers} active memberships";

            lblAvailableValue.Text = stats.AvailableBooks.ToString();
            lblBorrowedValue.Text = stats.BorrowedBooks.ToString();
            lblOverdueValue.Text = stats.OverdueBooks.ToString();
            lblFinesValue.Text = $"${stats.TotalOutstandingFines:0.00}";
        }

        private void UpdateRecentActivitiesFeed(string sourceArea, string summaryMessage)
        {
            if (IsDisposed) return;

            lvRecentActivities.BeginUpdate();
            lvRecentActivities.Items.Clear();

            foreach (ActivityLogItem log in LibraryStore.Activities)
            {
                var item = new ListViewItem(log.Timestamp.ToString("HH:mm:ss"));
                item.SubItems.Add(log.ActionType);
                item.SubItems.Add(log.Description);
                lvRecentActivities.Items.Add(item);
            }

            lvRecentActivities.EndUpdate();
        }

        private void lvRecentActivities_MouseClick(object? sender, MouseEventArgs e)
        {
            ListViewItem? clicked = lvRecentActivities.GetItemAt(e.X, e.Y);
            if (clicked != null && clicked.SubItems.Count >= 3)
            {
                lblFooterStatus.Text = $"Activity [{clicked.Text}] {clicked.SubItems[1].Text}: {clicked.SubItems[2].Text}";
            }
        }

        private void btnQuickBooks_Click(object? sender, EventArgs e) => NavigationHelper.NavigateTo(NavPage.Books, this);
        private void btnQuickMembers_Click(object? sender, EventArgs e) => NavigationHelper.NavigateTo(NavPage.Members, this);
        private void btnQuickBorrow_Click(object? sender, EventArgs e) => NavigationHelper.NavigateTo(NavPage.BorrowReturn, this);
        private void btnQuickCategories_Click(object? sender, EventArgs e) => NavigationHelper.NavigateTo(NavPage.Categories, this);
        private void btnQuickReports_Click(object? sender, EventArgs e) => NavigationHelper.NavigateTo(NavPage.Reports, this);
        private void btnQuickCalculator_Click(object? sender, EventArgs e) => NavigationHelper.NavigateTo(NavPage.FineCalculator, this);
        private void lnkViewOverdue_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => NavigationHelper.NavigateTo(NavPage.Reports, this);
        private void lnkAboutSystem_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => NavigationHelper.NavigateTo(NavPage.About, this);
    }
}
