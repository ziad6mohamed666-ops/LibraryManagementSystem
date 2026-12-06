using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class BorrowReturnForm : BaseLibraryForm
    {
        private BorrowTransaction? _selectedTransaction;

        public BorrowReturnForm()
            : base(NavPage.BorrowReturn, "Borrow & Return Desk", "Issue loans, track due dates, process returns, and settle overdue fines")
        {
            InitializeComponent();
        }

        private void BorrowReturnForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.ApplyRoundedCard(pnlHistory);
            ThemeHelper.StyleGroupBox(grpBorrow);
            ThemeHelper.StyleGroupBox(grpReturnBox);

            ThemeHelper.StyleComboBox(cmbMember);
            ThemeHelper.StyleComboBox(cmbBook);
            ThemeHelper.StyleDomainUpDown(dudDurationPreset);
            ThemeHelper.StyleNumericUpDown(numBorrowDays);
            ThemeHelper.StyleTextBox(txtDueDate, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtSelectedTx, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtOverdueDays, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtCalculatedFine, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtFilterHistory);
            ThemeHelper.StyleCheckBox(chkOpenOnly);

            ThemeHelper.StyleButton(btnIssueLoan, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btnReturnBook, ButtonVariant.Success);

            ThemeHelper.ApplyDarkListView(lvTransactions);

            dudDurationPreset.Items.Clear();
            dudDurationPreset.Items.AddRange(new[]
            {
                "Short Loan (7 Days)",
                "Standard (14 Days)",
                "Extended (21 Days)",
                "Faculty Loan (30 Days)"
            });
            dudDurationPreset.SelectedIndex = 1;

            RefreshView();
        }

        public override void RefreshView()
        {
            PopulateMemberAndBookCombos();
            UpdateDueDatePreview();
            BindTransactionsListView();
            ClearSelectedReturnPanel();
        }

        private void PopulateMemberAndBookCombos()
        {
            string? prevMember = (cmbMember.SelectedItem as Member)?.MemberId;
            cmbMember.Items.Clear();
            foreach (Member m in LibraryStore.Members.OrderBy(m => m.FullName))
            {
                cmbMember.Items.Add(m);
            }
            if (cmbMember.Items.Count > 0)
            {
                int idx = prevMember != null
                    ? LibraryStore.Members.OrderBy(m => m.FullName).ToList().FindIndex(m => m.MemberId == prevMember)
                    : 0;
                cmbMember.SelectedIndex = idx >= 0 ? idx : 0;
            }

            string? prevBook = (cmbBook.SelectedItem as Book)?.BookId;
            cmbBook.Items.Clear();
            foreach (Book b in LibraryStore.Books.OrderBy(b => b.Title))
            {
                cmbBook.Items.Add(b);
            }
            if (cmbBook.Items.Count > 0)
            {
                int idx = prevBook != null
                    ? LibraryStore.Books.OrderBy(b => b.Title).ToList().FindIndex(b => b.BookId == prevBook)
                    : 0;
                cmbBook.SelectedIndex = idx >= 0 ? idx : 0;
            }
        }

        private void BindTransactionsListView()
        {
            string query = txtFilterHistory.Text.Trim();
            bool openOnly = chkOpenOnly.Checked;

            List<BorrowTransaction> filtered = LibraryStore.Transactions
                .Where(t => !openOnly || !t.IsReturned)
                .Where(t => string.IsNullOrWhiteSpace(query) ||
                    t.TransactionId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    t.MemberName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    t.BookTitle.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            lvTransactions.BeginUpdate();
            lvTransactions.Items.Clear();
            lvTransactions.Groups.Clear();

            var grpOverdue = new ListViewGroup("Overdue Loans", HorizontalAlignment.Left);
            var grpActive = new ListViewGroup("Active Loans", HorizontalAlignment.Left);
            var grpReturned = new ListViewGroup("Returned History", HorizontalAlignment.Left);
            lvTransactions.Groups.AddRange(new[] { grpOverdue, grpActive, grpReturned });

            foreach (BorrowTransaction tx in filtered)
            {
                ListViewGroup targetGroup = tx.Status switch
                {
                    TransactionStatus.Overdue => grpOverdue,
                    TransactionStatus.Active => grpActive,
                    _ => grpReturned
                };

                var item = new ListViewItem(tx.TransactionId)
                {
                    Tag = tx,
                    Group = targetGroup
                };
                item.SubItems.Add(tx.MemberName);
                item.SubItems.Add(tx.BookTitle);
                item.SubItems.Add(tx.BorrowDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add(tx.DueDate.ToString("yyyy-MM-dd"));
                item.SubItems.Add(tx.OverdueDays > 0 ? $"{tx.OverdueDays}d" : "0d");
                item.SubItems.Add($"${tx.CalculatedFine:0.00}");
                item.SubItems.Add(tx.Status.ToString());

                lvTransactions.Items.Add(item);
            }

            lvTransactions.EndUpdate();

            int openCount = filtered.Count(t => !t.IsReturned);
            int overdueCount = filtered.Count(t => t.Status == TransactionStatus.Overdue);
            lblHistorySummary.Text = $"Showing {filtered.Count} transactions ({openCount} open, {overdueCount} overdue)";
        }

        private void ClearSelectedReturnPanel()
        {
            _selectedTransaction = null;
            txtSelectedTx.Text = "Select an active/overdue loan from the history table";
            txtOverdueDays.Text = "0 days";
            txtCalculatedFine.Text = "$0.00";
            btnReturnBook.Enabled = false;
        }

        private void UpdateDueDatePreview()
        {
            DateTime due = DateTime.Today.AddDays((int)numBorrowDays.Value);
            txtDueDate.Text = $"{due:dddd, yyyy-MM-dd} ({numBorrowDays.Value} days)";
        }

        private void cmbMember_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbMember.SelectedItem is Member m)
            {
                lblMemberNote.Text = m.IsActive
                    ? $"Status: Active ({m.MembershipType})"
                    : $"Status: SUSPENDED — Cannot borrow books";
                lblMemberNote.ForeColor = m.IsActive ? ThemeHelper.SuccessGreen : ThemeHelper.DangerRed;
            }
        }

        private void cmbBook_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbBook.SelectedItem is Book b)
            {
                lblBookAvailability.Text = b.AvailableCopies > 0
                    ? $"Available: {b.AvailableCopies} of {b.TotalCopies} copies"
                    : "Unavailable: 0 copies left on shelf";
                lblBookAvailability.ForeColor = b.AvailableCopies > 0 ? ThemeHelper.SuccessGreen : ThemeHelper.DangerRed;
            }
        }

        private void dudDurationPreset_SelectedItemChanged(object? sender, EventArgs e)
        {
            numBorrowDays.Value = dudDurationPreset.SelectedIndex switch
            {
                0 => 7,
                1 => 14,
                2 => 21,
                3 => 30,
                _ => 14
            };
        }

        private void numBorrowDays_ValueChanged(object? sender, EventArgs e)
        {
            UpdateDueDatePreview();
        }

        private void btnIssueLoan_Click(object? sender, EventArgs e)
        {
            if (cmbMember.SelectedItem is not Member member)
            {
                ValidationHelper.ShowWarning("Please select a registered member.");
                return;
            }
            if (cmbBook.SelectedItem is not Book book)
            {
                ValidationHelper.ShowWarning("Please select a book.");
                return;
            }

            var (success, message, _) = LibraryStore.BorrowBook(member.MemberId, book.BookId, (int)numBorrowDays.Value);
            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Cannot Register Borrow Transaction");
                return;
            }

            ValidationHelper.ShowSuccess(message, "Borrow Recorded");
            RefreshView();
        }

        private void lvTransactions_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvTransactions.SelectedItems.Count == 0 || lvTransactions.SelectedItems[0].Tag is not BorrowTransaction tx)
            {
                ClearSelectedReturnPanel();
                return;
            }

            _selectedTransaction = tx;
            txtSelectedTx.Text = $"{tx.TransactionId} — {tx.BookTitle} ({tx.MemberName})";
            txtOverdueDays.Text = $"{tx.OverdueDays} days";
            txtCalculatedFine.Text = $"${tx.CalculatedFine:0.00}";
            btnReturnBook.Enabled = !tx.IsReturned;
        }

        private void btnReturnBook_Click(object? sender, EventArgs e)
        {
            if (_selectedTransaction == null)
            {
                ValidationHelper.ShowWarning("Please select an unreturned transaction first.");
                return;
            }

            string confirmMsg = _selectedTransaction.OverdueDays > 0
                ? $"Return '{_selectedTransaction.BookTitle}'?\nOverdue: {_selectedTransaction.OverdueDays} days\nFine due: ${_selectedTransaction.CalculatedFine:0.00}"
                : $"Confirm return of '{_selectedTransaction.BookTitle}' by {_selectedTransaction.MemberName}?";

            if (!ValidationHelper.ConfirmAction(confirmMsg, "Confirm Book Return"))
                return;

            var (success, message) = LibraryStore.ReturnBook(_selectedTransaction.TransactionId);
            if (!success)
            {
                ValidationHelper.ShowWarning(message);
                return;
            }

            ValidationHelper.ShowSuccess(message, "Return Recorded");
            RefreshView();
        }

        private void lnkSendToFineCalc_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            int days = _selectedTransaction?.OverdueDays ?? 0;
            NavigationHelper.OpenFineCalculatorWithDays(days, this);
        }

        private void txtFilterHistory_TextChanged(object? sender, EventArgs e) => BindTransactionsListView();
        private void chkOpenOnly_CheckedChanged(object? sender, EventArgs e) => BindTransactionsListView();
    }
}
