using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Forms;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Helpers
{
    /// <summary>
    /// Coordinates smooth navigation across the 8 independent Windows Forms
    /// while preserving a single consistent window experience.
    /// </summary>
    public static class NavigationHelper
    {
        private static MainDashboardForm? _dashboard;
        private static readonly Dictionary<NavPage, BaseLibraryForm> _openPages = new Dictionary<NavPage, BaseLibraryForm>();
        private static bool _isSwitching;
        private static bool _isExiting;

        public static void RegisterDashboard(MainDashboardForm dashboard)
        {
            _dashboard = dashboard;
            _openPages[NavPage.Dashboard] = dashboard;
        }

        public static void NavigateTo(NavPage targetPage, BaseLibraryForm currentForm)
        {
            if (currentForm.CurrentNavPage == targetPage)
            {
                currentForm.RefreshView();
                return;
            }

            BaseLibraryForm targetForm = GetOrCreateForm(targetPage);

            _isSwitching = true;
            try
            {
                targetForm.StartPosition = FormStartPosition.Manual;
                targetForm.Location = currentForm.Location;
                targetForm.Size = currentForm.Size;

                targetForm.Show();
                targetForm.BringToFront();
                targetForm.RefreshView();

                currentForm.Hide();
            }
            finally
            {
                _isSwitching = false;
            }
        }

        public static void OpenFineCalculatorWithDays(int overdueDays, BaseLibraryForm currentForm)
        {
            if (_openPages.TryGetValue(NavPage.FineCalculator, out BaseLibraryForm? existing) && !existing.IsDisposed)
            {
                if (existing is FineCalculatorForm calc)
                {
                    calc.SetInitialOverdueDays(overdueDays);
                }
            }
            else
            {
                var calc = new FineCalculatorForm(overdueDays);
                _openPages[NavPage.FineCalculator] = calc;
            }

            NavigateTo(NavPage.FineCalculator, currentForm);
        }

        public static void HandleFormClosing(BaseLibraryForm closingForm, FormClosingEventArgs e)
        {
            if (_isExiting || _isSwitching)
                return;

            // Closing a secondary form returns cleanly to the Main Dashboard
            if (closingForm.CurrentNavPage != NavPage.Dashboard && _dashboard != null && !_dashboard.IsDisposed)
            {
                e.Cancel = true;
                NavigateTo(NavPage.Dashboard, closingForm);
                return;
            }

            // Closing the Main Dashboard exits the whole application cleanly
            _isExiting = true;
            Application.Exit();
        }

        public static void ExitApplication()
        {
            if (!ValidationHelper.ConfirmAction("Are you sure you want to exit Library Management System?\n(In-memory changes will reset when closed.)", "Exit Application"))
                return;

            _isExiting = true;
            Application.Exit();
        }

        private static BaseLibraryForm GetOrCreateForm(NavPage page)
        {
            if (_openPages.TryGetValue(page, out BaseLibraryForm? existing) && !existing.IsDisposed)
            {
                return existing;
            }

            BaseLibraryForm created = page switch
            {
                NavPage.Dashboard => _dashboard ?? new MainDashboardForm(),
                NavPage.Books => new BooksManagementForm(),
                NavPage.Members => new MembersManagementForm(),
                NavPage.BorrowReturn => new BorrowReturnForm(),
                NavPage.Categories => new CategoriesForm(),
                NavPage.Reports => new ReportsForm(),
                NavPage.FineCalculator => new FineCalculatorForm(),
                NavPage.About => new AboutForm(),
                _ => _dashboard ?? new MainDashboardForm()
            };

            _openPages[page] = created;
            return created;
        }
    }
}
