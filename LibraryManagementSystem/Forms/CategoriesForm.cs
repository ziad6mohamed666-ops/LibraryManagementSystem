using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class CategoriesForm : BaseLibraryForm
    {
        private ImageList? _categoryImageList;

        public CategoriesForm()
            : base(NavPage.Categories, "Categories Taxonomy", "Organize hierarchical book categories and explore books by branch")
        {
            InitializeComponent();
        }

        private void CategoriesForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.ApplyRoundedCard(pnlTreeCard);
            ThemeHelper.ApplyRoundedCard(pnlCategoryBooks);
            ThemeHelper.StyleGroupBox(grpAddCategory);

            ThemeHelper.StyleTreeView(tvCategories);
            ThemeHelper.StyleTextBox(txtSelectedPath, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtCategoryName);
            ThemeHelper.StyleTextBox(txtCategoryDesc);
            ThemeHelper.StyleComboBox(cmbParentCategory);
            ThemeHelper.StyleComboBox(cmbCategoryIcon);

            ThemeHelper.StyleButton(btnExpandAll, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnCollapseAll, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnRemoveCategory, ButtonVariant.Danger);
            ThemeHelper.StyleButton(btnAddCategory, ButtonVariant.Primary);

            ThemeHelper.ApplyDarkListView(lvCategoryBooks);

            _categoryImageList = AssetHelper.CreateCategoryImageList();
            tvCategories.ImageList = _categoryImageList;

            cmbCategoryIcon.Items.Clear();
            cmbCategoryIcon.Items.AddRange(new object[]
            {
                "folder", "tech", "code", "database", "ai", "science", "math", "book", "history", "business"
            });
            cmbCategoryIcon.SelectedIndex = 0;

            RefreshView();
        }

        public override void RefreshView()
        {
            PopulateParentCategoryCombo();
            PopulateCategoryTree();
        }

        private void PopulateCategoryTree()
        {
            string? selectedId = (tvCategories.SelectedNode?.Tag as CategoryItem)?.Id;

            tvCategories.BeginUpdate();
            tvCategories.Nodes.Clear();

            var nodeLookup = new Dictionary<string, TreeNode>();
            foreach (CategoryItem cat in LibraryStore.Categories)
            {
                var node = new TreeNode(cat.Name)
                {
                    Tag = cat,
                    ImageKey = cat.IconKey,
                    SelectedImageKey = cat.IconKey,
                    ToolTipText = cat.Description
                };
                nodeLookup[cat.Id] = node;
            }

            foreach (CategoryItem cat in LibraryStore.Categories)
            {
                TreeNode node = nodeLookup[cat.Id];
                if (cat.ParentId != null && nodeLookup.TryGetValue(cat.ParentId, out TreeNode? parentNode))
                {
                    parentNode.Nodes.Add(node);
                }
                else
                {
                    tvCategories.Nodes.Add(node);
                }
            }

            tvCategories.ExpandAll();
            tvCategories.EndUpdate();

            if (selectedId != null && nodeLookup.TryGetValue(selectedId, out TreeNode? toSelect))
            {
                tvCategories.SelectedNode = toSelect;
            }
            else if (tvCategories.Nodes.Count > 0)
            {
                tvCategories.SelectedNode = tvCategories.Nodes[0];
            }
        }

        private void PopulateParentCategoryCombo()
        {
            cmbParentCategory.Items.Clear();
            foreach (CategoryItem cat in LibraryStore.Categories)
            {
                cmbParentCategory.Items.Add(cat);
            }
            if (cmbParentCategory.Items.Count > 0)
            {
                cmbParentCategory.SelectedIndex = 0;
            }
        }

        private void tvCategories_MouseDown(object? sender, MouseEventArgs e)
        {
            // Section 4: MouseDown selects the TreeNode directly under the pointer
            TreeNode? hit = tvCategories.GetNodeAt(e.X, e.Y);
            if (hit != null)
            {
                tvCategories.SelectedNode = hit;
            }
        }

        private void tvCategories_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is not CategoryItem cat)
                return;

            txtSelectedPath.Text = e.Node.FullPath;

            // Sync parent combo for quick child creation
            int idx = LibraryStore.Categories.FindIndex(c => c.Id == cat.Id);
            if (idx >= 0 && idx < cmbParentCategory.Items.Count)
                cmbParentCategory.SelectedIndex = idx;

            LoadBooksForCategory(cat);
        }

        private void LoadBooksForCategory(CategoryItem category)
        {
            HashSet<string> matchingNames = LibraryStore.GetCategorySubtreeNames(category.Id);
            List<Book> matchingBooks = LibraryStore.Books
                .Where(b => matchingNames.Contains(b.Category))
                .ToList();

            lvCategoryBooks.BeginUpdate();
            lvCategoryBooks.Items.Clear();

            foreach (Book b in matchingBooks)
            {
                var item = new ListViewItem(b.BookId) { Tag = b };
                item.SubItems.Add(b.Title);
                item.SubItems.Add(b.Author);
                item.SubItems.Add(b.Category);
                item.SubItems.Add($"{b.AvailableCopies}/{b.TotalCopies}");
                lvCategoryBooks.Items.Add(item);
            }

            lvCategoryBooks.EndUpdate();
            lblCategoryBooksTitle.Text = $"Books in '{category.Name}'";
            lblCategoryBooksCount.Text = $"Showing {matchingBooks.Count} book(s) across '{category.Name}' and its subcategories.";
        }

        private void btnAddCategory_Click(object? sender, EventArgs e)
        {
            if (!ValidationHelper.IsRequired(txtCategoryName.Text, "Category Name", txtCategoryName))
                return;

            string parentId = (cmbParentCategory.SelectedItem as CategoryItem)?.Id ?? "CAT-ROOT";
            string iconKey = cmbCategoryIcon.SelectedItem?.ToString() ?? "folder";

            var (success, message, created) = LibraryStore.AddCategory(
                txtCategoryName.Text,
                parentId,
                iconKey,
                txtCategoryDesc.Text);

            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Category Creation Failed");
                return;
            }

            txtCategoryName.Clear();
            txtCategoryDesc.Clear();
            RefreshView();

            if (created != null)
            {
                SelectNodeByCategoryId(tvCategories.Nodes, created.Id);
            }
            ValidationHelper.ShowSuccess(message, "Category Added");
        }

        private bool SelectNodeByCategoryId(TreeNodeCollection nodes, string id)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Tag is CategoryItem c && c.Id == id)
                {
                    tvCategories.SelectedNode = node;
                    return true;
                }
                if (SelectNodeByCategoryId(node.Nodes, id))
                    return true;
            }
            return false;
        }

        private void btnRemoveCategory_Click(object? sender, EventArgs e)
        {
            if (tvCategories.SelectedNode?.Tag is not CategoryItem cat)
            {
                ValidationHelper.ShowWarning("Please select a category node to remove.");
                return;
            }

            if (!ValidationHelper.ConfirmAction($"Remove category '{cat.Name}'?", "Confirm Category Removal"))
                return;

            var (success, message) = LibraryStore.RemoveCategory(cat.Id);
            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Cannot Remove Category");
                return;
            }

            RefreshView();
            ValidationHelper.ShowSuccess(message, "Category Removed");
        }

        private void btnExpandAll_Click(object? sender, EventArgs e) => tvCategories.ExpandAll();
        private void btnCollapseAll_Click(object? sender, EventArgs e) => tvCategories.CollapseAll();
        private void lnkGoToBooks_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e) => NavigationHelper.NavigateTo(NavPage.Books, this);
    }
}
