using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// Base Windows Form inherited by all 8 application pages (Section 1 Form Inheritance).
    /// Provides the shared dark navy sidebar, header bar, status footer, and navigation events.
    /// </summary>
    public partial class BaseLibraryForm : Form
    {
        private readonly Dictionary<NavPage, Button> _navButtons = new Dictionary<NavPage, Button>();
        private string _pageTitle = "Library Management System";
        private string _pageSubtitle = "Central catalog, circulation, and analytics";
        private NavPage _currentNavPage = NavPage.Dashboard;

        // Custom Form Properties (Section 2)
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PageTitle
        {
            get => _pageTitle;
            set
            {
                _pageTitle = value;
                if (lblPageTitle != null) lblPageTitle.Text = value;
                Text = $"{value} — Library Management System";
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PageSubtitle
        {
            get => _pageSubtitle;
            set
            {
                _pageSubtitle = value;
                if (lblPageSubtitle != null) lblPageSubtitle.Text = value;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public NavPage CurrentNavPage
        {
            get => _currentNavPage;
            set
            {
                _currentNavPage = value;
                HighlightActiveNavButton();
            }
        }

        public BaseLibraryForm()
        {
            InitializeComponent();
        }

        protected BaseLibraryForm(NavPage page, string title, string subtitle) : this()
        {
            CurrentNavPage = page;
            PageTitle = title;
            PageSubtitle = subtitle;
        }

        private void BaseLibraryForm_Load(object? sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            LibraryStore.EnsureInitialized();

            // Keep base docked shell behind child Dock.Fill panels
            pnlFooter.SendToBack();
            pnlTopHeader.SendToBack();
            pnlSidebar.SendToBack();

            picBrandLogo.Image = AssetHelper.LoadAppLogo();
            ThemeHelper.StyleButton(btnExitApp, ButtonVariant.Danger);

            BuildSidebarNavigation();
            HighlightActiveNavButton();

            // Subscribe to shared store delegate event (Section 4)
            LibraryStore.DataChanged -= OnSharedDataChanged;
            LibraryStore.DataChanged += OnSharedDataChanged;

            ThemeHelper.DisableAllMnemonics(this);

            // Paint subtle bottom border on header
            pnlTopHeader.Paint += (s, pe) =>
            {
                using var pen = new Pen(ThemeHelper.BorderColor, 1);
                pe.Graphics.DrawLine(pen, 0, pnlTopHeader.Height - 1, pnlTopHeader.Width, pnlTopHeader.Height - 1);
            };
        }

        private void OnSharedDataChanged(string sourceArea, string summaryMessage)
        {
            if (IsDisposed) return;
            lblFooterStatus.Text = $"Last update [{DateTime.Now:HH:mm:ss}] ({sourceArea}): {summaryMessage}";
        }

        /// <summary>
        /// Programmatically creates sidebar navigation buttons (Section 2).
        /// </summary>
        private void BuildSidebarNavigation()
        {
            if (_navButtons.Count > 0) return;

            pnlNavButtons.Controls.Clear();

            var items = new (NavPage Page, string Label, int TabIndex)[]
            {
                (NavPage.Dashboard,      "  Dashboard",        10),
                (NavPage.Books,          "  Books Catalog",    11),
                (NavPage.Members,        "  Members",          12),
                (NavPage.BorrowReturn,   "  Borrow & Return",  13),
                (NavPage.Categories,     "  Categories",       14),
                (NavPage.Reports,        "  Reports",          15),
                (NavPage.FineCalculator, "  Fine Calculator",  16),
                (NavPage.About,          "  About System",     17)
            };

            // Add in reverse order when using DockStyle.Top so the first item stays at the top
            for (int i = items.Length - 1; i >= 0; i--)
            {
                var (page, label, tabIdx) = items[i];
                var btn = new Button
                {
                    Name = $"btnNav_{page}",
                    Text = label,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Dock = DockStyle.Top,
                    Height = 44,
                    TabIndex = tabIdx,
                    Tag = page,
                    Padding = new Padding(10, 0, 8, 0),
                    Margin = new Padding(0, 0, 0, 6)
                };

                btn.Click += SidebarNavButton_Click;
                ThemeHelper.StyleButton(btn, ButtonVariant.Sidebar);

                var spacer = new Panel
                {
                    Dock = DockStyle.Top,
                    Height = 6,
                    BackColor = Color.Transparent
                };

                pnlNavButtons.Controls.Add(spacer);
                pnlNavButtons.Controls.Add(btn);
                _navButtons[page] = btn;
            }
        }

        private void HighlightActiveNavButton()
        {
            foreach (var pair in _navButtons)
            {
                bool active = pair.Key == CurrentNavPage;
                ThemeHelper.StyleButton(pair.Value, active ? ButtonVariant.SidebarActive : ButtonVariant.Sidebar);
            }
        }

        private void SidebarNavButton_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is NavPage targetPage)
            {
                NavigationHelper.NavigateTo(targetPage, this);
            }
        }

        private void btnExitApp_Click(object? sender, EventArgs e)
        {
            NavigationHelper.ExitApplication();
        }

        private void lnkFooterCalculator_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationHelper.NavigateTo(NavPage.FineCalculator, this);
        }

        private void BaseLibraryForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            NavigationHelper.HandleFormClosing(this, e);
        }

        /// <summary>
        /// Overridden by derived forms to refresh displayed records when navigated to.
        /// </summary>
        public virtual void RefreshView()
        {
        }
    }
}
