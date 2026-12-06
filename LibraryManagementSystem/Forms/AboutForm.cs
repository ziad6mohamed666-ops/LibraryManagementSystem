using System;
using System.Windows.Forms;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class AboutForm : BaseLibraryForm
    {
        public AboutForm()
            : base(NavPage.About, "About Library Management System", "Architecture overview, storage notice, and course concept index")
        {
            InitializeComponent();
        }

        private void AboutForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.ApplyRoundedCard(pnlHeaderCard, ThemeHelper.AccentBlue);
            ThemeHelper.ApplyRoundedCard(pnlConceptMatrix);
            ThemeHelper.ApplyDarkListView(lvConcepts);

            picAboutLogo.Image = AssetHelper.LoadAppLogo();
            PopulateCourseConceptMatrix();
        }

        private void PopulateCourseConceptMatrix()
        {
            lvConcepts.BeginUpdate();
            lvConcepts.Items.Clear();
            lvConcepts.Groups.Clear();

            var g1 = new ListViewGroup("Section 1 — Forms, Inheritance & Application Lifecycle", HorizontalAlignment.Left);
            var g2 = new ListViewGroup("Section 2 — Events, Enums, Properties & Dynamic Controls", HorizontalAlignment.Left);
            var g3 = new ListViewGroup("Section 3 — Core Standard Controls", HorizontalAlignment.Left);
            var g4 = new ListViewGroup("Section 4 — Delegates, Multi-Handlers, Mouse Events & Math", HorizontalAlignment.Left);
            var g5 = new ListViewGroup("Section 5 — UpDowns, ListView Groups, TreeView & ImageLists", HorizontalAlignment.Left);
            lvConcepts.Groups.AddRange(new[] { g1, g2, g3, g4, g5 });

            AddRow(g1, "Form Inheritance & Constructors", "BaseLibraryForm -> all 8 forms", "Shared sidebar/header shell & FineCalculatorForm(int days)");
            AddRow(g1, "InitializeComponent & Properties", "All *.Designer.cs files", "Name, Text, Size, StartPosition, AutoScaleMode, FormBorderStyle");
            AddRow(g1, "Main() & Application.Run()", "Program.cs", "Launches MainDashboardForm centered on screen");

            AddRow(g2, "Form Load & Control Events", "All forms", "Populating data on Load, Click, SelectedIndexChanged, TextChanged");
            AddRow(g2, "MessageBox + Buttons & Icons", "ValidationHelper & CRUD forms", "Confirmation YesNo/Question, Warning, Error, Information alerts");
            AddRow(g2, "Custom Properties & Enums", "BaseLibraryForm, Enums.cs", "PageTitle, CurrentNavPage, SelectedBookId, MembershipType, BookStatus");
            AddRow(g2, "Dynamic Controls, Dock & TabIndex", "BaseLibraryForm.BuildSidebarNavigation", "Programmatic sidebar Buttons with DockStyle and logical TabIndex");

            AddRow(g3, "Label, LinkLabel, PictureBox", "Dashboard, Books, About, Footer", "KPI stats, quick navigation links, book covers & app logo");
            AddRow(g3, "GroupBox, Panel, Button", "All forms", "Grouped form inputs, rounded dashboard cards, flat action buttons");
            AddRow(g3, "CheckBox, RadioButton, ComboBox", "Members, Books, Borrow, Reports", "Membership Type radios, Status checkboxes, Category/Book/Member combos");

            AddRow(g4, "Delegates & Multi-Handler Events", "LibraryStore.DataChanged, FineCalculator", "Dashboard attaches 2 handlers; Calculate attaches 2 handlers");
            AddRow(g4, "MouseClick & MouseDown", "Dashboard, Books, Categories", "Card clicks, cover preview info, TreeView GetNodeAt on MouseDown");
            AddRow(g4, "TextBox, ReadOnly & Math", "FineCalculator, Borrow, Books", "ReadOnly IDs/outputs, overdue day diffs, discount & fine formulas");

            AddRow(g5, "NumericUpDown & DomainUpDown", "Books, BorrowReturn, FineCalculator", "Quantities, loan days, fine rates, editions, presets, sort order");
            AddRow(g5, "ListView Details & Groups", "Members, Borrow, Reports, About", "Details columns with semantic ListViewGroup categorization");
            AddRow(g5, "LargeImageList & SmallImageList", "BooksManagementForm, ReportsForm", "Status icons in Details view and 64x64 book covers in LargeIcon view");
            AddRow(g5, "TreeView, TreeNode & ImageList", "CategoriesForm", "Hierarchical category taxonomy with node icons and book filtering");

            lvConcepts.EndUpdate();
        }

        private void AddRow(ListViewGroup group, string concept, string where, string role)
        {
            var item = new ListViewItem(concept) { Group = group };
            item.SubItems.Add(where);
            item.SubItems.Add(role);
            lvConcepts.Items.Add(item);
        }

        private void lnkBackDashboard_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationHelper.NavigateTo(NavPage.Dashboard, this);
        }
    }
}
