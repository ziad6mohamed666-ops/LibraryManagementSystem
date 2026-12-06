using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class BooksManagementForm : BaseLibraryForm
    {
        private ImageList? _smallImages;
        private ImageList? _largeImages;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedBookId { get; private set; } = string.Empty;

        public BooksManagementForm()
            : base(NavPage.Books, "Books Catalog Management", "Add, edit, search, and inspect book covers and stock")
        {
            InitializeComponent();
        }

        private void BooksManagementForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.ApplyRoundedCard(pnlCatalogList);
            ThemeHelper.StyleGroupBox(grpBookDetails);
            ThemeHelper.StyleTextBox(txtBookId);
            ThemeHelper.StyleTextBox(txtTitle);
            ThemeHelper.StyleTextBox(txtAuthor);
            ThemeHelper.StyleTextBox(txtPublisher);
            ThemeHelper.StyleTextBox(txtCoverPath, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtSearchBooks);
            ThemeHelper.StyleComboBox(cmbCategory);
            ThemeHelper.StyleDomainUpDown(dudEdition);
            ThemeHelper.StyleNumericUpDown(numPublishYear);
            ThemeHelper.StyleNumericUpDown(numTotalCopies);
            ThemeHelper.StyleNumericUpDown(numAvailableCopies);
            ThemeHelper.StyleRadioButton(rbDetailsView);
            ThemeHelper.StyleRadioButton(rbCoverView);

            ThemeHelper.StyleButton(btnAddBook, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btnUpdateBook, ButtonVariant.Success);
            ThemeHelper.StyleButton(btnDeleteBook, ButtonVariant.Danger);
            ThemeHelper.StyleButton(btnClearForm, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnBrowseCover, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnResetSearch, ButtonVariant.Secondary);

            ThemeHelper.ApplyDarkListView(lvBooks);

            // Populate DomainUpDown editions (Section 5)
            dudEdition.Items.Clear();
            dudEdition.Items.AddRange(new[]
            {
                "1st Edition",
                "2nd Edition",
                "3rd Edition",
                "Revised Edition",
                "Collector's Edition"
            });
            dudEdition.SelectedIndex = 0;

            RefreshView();
            ClearInputForm();
        }

        public override void RefreshView()
        {
            PopulateCategoriesDropdown();
            BindBooksListView(txtSearchBooks.Text);
        }

        private void PopulateCategoriesDropdown()
        {
            string previous = cmbCategory.SelectedItem?.ToString() ?? string.Empty;
            cmbCategory.Items.Clear();
            foreach (string cat in LibraryStore.GetAssignableCategoryNames())
            {
                cmbCategory.Items.Add(cat);
            }
            if (cmbCategory.Items.Count > 0)
            {
                int idx = !string.IsNullOrEmpty(previous) ? cmbCategory.Items.IndexOf(previous) : 0;
                cmbCategory.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private void BindBooksListView(string filterText)
        {
            string query = filterText.Trim();
            List<Book> filtered = string.IsNullOrWhiteSpace(query)
                ? LibraryStore.Books.ToList()
                : LibraryStore.Books.Where(b =>
                    b.BookId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

            // Rebuild SmallImageList and LargeImageList (Section 5)
            _smallImages?.Dispose();
            _largeImages?.Dispose();
            (_smallImages, _largeImages) = AssetHelper.CreateBookImageLists(filtered);

            lvBooks.BeginUpdate();
            lvBooks.Items.Clear();
            lvBooks.SmallImageList = _smallImages;
            lvBooks.LargeImageList = _largeImages;
            lvBooks.View = rbCoverView.Checked ? View.LargeIcon : View.Details;

            foreach (Book book in filtered)
            {
                string smallKey = book.Status switch
                {
                    BookStatus.Available => "available",
                    BookStatus.Limited => "limited",
                    _ => "out"
                };

                string displayText = rbCoverView.Checked ? book.Title : book.BookId;
                var item = new ListViewItem(displayText)
                {
                    Tag = book,
                    ImageKey = rbCoverView.Checked ? book.BookId : smallKey
                };

                item.SubItems.Add(book.Title);
                item.SubItems.Add(book.Author);
                item.SubItems.Add(book.Category);
                item.SubItems.Add($"{book.AvailableCopies}/{book.TotalCopies}");
                item.SubItems.Add(book.Status.ToString());
                lvBooks.Items.Add(item);
            }

            lvBooks.EndUpdate();
            lblCatalogSummary.Text = $"Showing {filtered.Count} of {LibraryStore.Books.Count} catalog titles ({filtered.Sum(b => b.AvailableCopies)} available copies)";
        }

        private void ClearInputForm()
        {
            SelectedBookId = string.Empty;
            ThemeHelper.StyleTextBox(txtBookId, isReadOnly: false);
            txtBookId.Text = SuggestNextBookId();
            txtTitle.Clear();
            txtAuthor.Clear();
            txtPublisher.Clear();
            txtCoverPath.Clear();
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
            dudEdition.SelectedIndex = 0;
            numPublishYear.Value = 2024;
            numTotalCopies.Value = 3;
            numAvailableCopies.Value = 3;

            UpdateCoverPreview(string.Empty, "New Book", "Catalog");
            btnAddBook.Enabled = true;
            btnUpdateBook.Enabled = false;
            btnDeleteBook.Enabled = false;
            lvBooks.SelectedItems.Clear();
            txtTitle.Focus();
        }

        private string SuggestNextBookId()
        {
            int num = 109;
            while (LibraryStore.Books.Any(b => b.BookId.Equals($"BK-{num}", StringComparison.OrdinalIgnoreCase)))
            {
                num++;
            }
            return $"BK-{num}";
        }

        private void UpdateCoverPreview(string path, string title, string category)
        {
            Image? old = picBookCover.Image;
            picBookCover.Image = AssetHelper.LoadBookCover(path, title, category);
            old?.Dispose();
        }

        private bool TryBuildValidatedBook(out Book book)
        {
            book = new Book();

            if (!ValidationHelper.IsRequired(txtBookId.Text, "Book ID", txtBookId)) return false;
            if (!ValidationHelper.IsRequired(txtTitle.Text, "Book Title", txtTitle)) return false;
            if (!ValidationHelper.IsRequired(txtAuthor.Text, "Author", txtAuthor)) return false;
            if (!ValidationHelper.IsRequired(txtPublisher.Text, "Publisher", txtPublisher)) return false;

            if (cmbCategory.SelectedItem == null)
            {
                ValidationHelper.ShowWarning("Please select a category.");
                cmbCategory.Focus();
                return false;
            }

            int total = (int)numTotalCopies.Value;
            int available = (int)numAvailableCopies.Value;
            if (available > total)
            {
                ValidationHelper.ShowWarning("Available copies cannot exceed total book quantity.");
                numAvailableCopies.Focus();
                return false;
            }

            book = new Book
            {
                BookId = txtBookId.Text.Trim().ToUpperInvariant(),
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Publisher = txtPublisher.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString()!,
                Edition = dudEdition.Text,
                PublishYear = (int)numPublishYear.Value,
                TotalCopies = total,
                AvailableCopies = available,
                CoverImagePath = txtCoverPath.Text.Trim()
            };
            return true;
        }

        private void btnAddBook_Click(object? sender, EventArgs e)
        {
            if (!TryBuildValidatedBook(out Book book)) return;

            var (success, message) = LibraryStore.AddBook(book);
            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Duplicate or Invalid Book");
                txtBookId.Focus();
                return;
            }

            ValidationHelper.ShowSuccess(message, "Book Added");
            BindBooksListView(txtSearchBooks.Text);
            ClearInputForm();
        }

        private void btnUpdateBook_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SelectedBookId))
            {
                ValidationHelper.ShowWarning("Please select an existing book from the list to update.");
                return;
            }

            if (!TryBuildValidatedBook(out Book updated)) return;
            updated.BookId = SelectedBookId;

            var (success, message) = LibraryStore.UpdateBook(updated);
            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Update Failed");
                return;
            }

            ValidationHelper.ShowSuccess(message, "Book Updated");
            BindBooksListView(txtSearchBooks.Text);
        }

        private void btnDeleteBook_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SelectedBookId))
            {
                ValidationHelper.ShowWarning("Please select a book to delete.");
                return;
            }

            if (!ValidationHelper.ConfirmAction($"Delete book '{txtTitle.Text}' ({SelectedBookId}) from the catalog?", "Confirm Book Deletion"))
                return;

            var (success, message) = LibraryStore.DeleteBook(SelectedBookId);
            if (!success)
            {
                ValidationHelper.ShowError(message, "Cannot Delete Book");
                return;
            }

            ValidationHelper.ShowSuccess(message, "Book Deleted");
            BindBooksListView(txtSearchBooks.Text);
            ClearInputForm();
        }

        private void btnClearForm_Click(object? sender, EventArgs e)
        {
            ClearInputForm();
        }

        private void btnBrowseCover_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Book Cover Image",
                Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp",
                InitialDirectory = System.IO.Directory.Exists(AssetHelper.CoversDirectory)
                    ? AssetHelper.CoversDirectory
                    : Environment.GetFolderPath(Environment.SpecialFolder.MyPictures)
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtCoverPath.Text = dialog.FileName;
                UpdateCoverPreview(dialog.FileName, txtTitle.Text, cmbCategory.Text);
            }
        }

        private void lvBooks_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvBooks.SelectedItems.Count == 0 || lvBooks.SelectedItems[0].Tag is not Book book)
                return;

            SelectedBookId = book.BookId;
            ThemeHelper.StyleTextBox(txtBookId, isReadOnly: true);
            txtBookId.Text = book.BookId;
            txtTitle.Text = book.Title;
            txtAuthor.Text = book.Author;
            txtPublisher.Text = book.Publisher;

            int catIdx = cmbCategory.Items.IndexOf(book.Category);
            if (catIdx >= 0) cmbCategory.SelectedIndex = catIdx;

            int edIdx = dudEdition.Items.IndexOf(book.Edition);
            dudEdition.SelectedIndex = edIdx >= 0 ? edIdx : 0;

            numPublishYear.Value = Math.Clamp(book.PublishYear, (int)numPublishYear.Minimum, (int)numPublishYear.Maximum);
            numTotalCopies.Value = Math.Clamp(book.TotalCopies, (int)numTotalCopies.Minimum, (int)numTotalCopies.Maximum);
            numAvailableCopies.Value = Math.Clamp(book.AvailableCopies, (int)numAvailableCopies.Minimum, (int)numAvailableCopies.Maximum);
            txtCoverPath.Text = book.CoverImagePath;

            UpdateCoverPreview(book.CoverImagePath, book.Title, book.Category);

            btnAddBook.Enabled = false;
            btnUpdateBook.Enabled = true;
            btnDeleteBook.Enabled = true;
        }

        private void lvBooks_MouseClick(object? sender, MouseEventArgs e)
        {
            ListViewItem? item = lvBooks.GetItemAt(e.X, e.Y);
            if (item?.Tag is Book book)
            {
                lblFooterStatus.Text = $"Selected: {book.BookId} — '{book.Title}' by {book.Author} ({book.AvailableCopies}/{book.TotalCopies} available)";
            }
        }

        private void picBookCover_MouseClick(object? sender, MouseEventArgs e)
        {
            string title = string.IsNullOrWhiteSpace(txtTitle.Text) ? "Untitled Book" : txtTitle.Text;
            string info = string.IsNullOrWhiteSpace(txtCoverPath.Text)
                ? "Using auto-generated cover preview."
                : $"Cover file: {txtCoverPath.Text}";
            ValidationHelper.ShowSuccess($"{title}\n{info}", "Cover Preview Info");
        }

        private void numTotalCopies_ValueChanged(object? sender, EventArgs e)
        {
            if (numAvailableCopies.Value > numTotalCopies.Value)
            {
                numAvailableCopies.Value = numTotalCopies.Value;
            }
        }

        private void txtSearchBooks_TextChanged(object? sender, EventArgs e)
        {
            BindBooksListView(txtSearchBooks.Text);
        }

        private void btnResetSearch_Click(object? sender, EventArgs e)
        {
            txtSearchBooks.Clear();
            BindBooksListView(string.Empty);
        }

        private void ViewMode_CheckedChanged(object? sender, EventArgs e)
        {
            if (IsHandleCreated)
            {
                BindBooksListView(txtSearchBooks.Text);
            }
        }

        private void lnkManageCategories_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationHelper.NavigateTo(NavPage.Categories, this);
        }
    }
}
