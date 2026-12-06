using System;
using System.ComponentModel;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class FineCalculatorForm : BaseLibraryForm
    {
        private int _initialDays = 5;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public decimal CalculatedFinalAmount { get; private set; }

        public FineCalculatorForm()
            : base(NavPage.FineCalculator, "Overdue Fine Calculator", "Calculate late return penalties, optional discounts, and final balances")
        {
            InitializeComponent();
        }

        // Overloaded constructor (Section 1)
        public FineCalculatorForm(int initialOverdueDays) : this()
        {
            _initialDays = Math.Max(0, initialOverdueDays);
        }

        public void SetInitialOverdueDays(int days)
        {
            _initialDays = Math.Max(0, days);
            if (IsHandleCreated)
            {
                numOverdueDays.Value = Math.Clamp(_initialDays, (int)numOverdueDays.Minimum, (int)numOverdueDays.Maximum);
                PerformFineCalculation();
            }
        }

        private void FineCalculatorForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.StyleGroupBox(grpInputs);
            ThemeHelper.StyleGroupBox(grpOutputs);
            ThemeHelper.StyleNumericUpDown(numOverdueDays);
            ThemeHelper.StyleNumericUpDown(numFinePerDay);
            ThemeHelper.StyleNumericUpDown(numDiscountPercent);
            ThemeHelper.StyleCheckBox(chkApplyDiscount);

            ThemeHelper.StyleTextBox(txtTotalFine, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtDiscountAmount, isReadOnly: true);
            ThemeHelper.StyleTextBox(txtFinalAmount, isReadOnly: true);
            txtFinalAmount.ForeColor = ThemeHelper.SuccessGreen;

            ThemeHelper.StyleButton(btnCalculate, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btnReset, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnClose, ButtonVariant.Danger);

            // Section 4: Attach MULTIPLE event handlers to a single button Click event
            btnCalculate.Click -= CalculateFine_Handler;
            btnCalculate.Click -= UpdateCalculationSummary_Handler;
            btnCalculate.Click += CalculateFine_Handler;
            btnCalculate.Click += UpdateCalculationSummary_Handler;

            numOverdueDays.Value = Math.Clamp(_initialDays, (int)numOverdueDays.Minimum, (int)numOverdueDays.Maximum);
            PerformFineCalculation();
        }

        private void CalculateFine_Handler(object? sender, EventArgs e)
        {
            PerformFineCalculation();
        }

        private void UpdateCalculationSummary_Handler(object? sender, EventArgs e)
        {
            int days = (int)numOverdueDays.Value;
            decimal rate = numFinePerDay.Value;
            decimal discPct = chkApplyDiscount.Checked ? numDiscountPercent.Value : 0m;

            lblFormulaPreview.Text =
                $"Formula: {days} day(s) × ${rate:0.00}/day = {txtTotalFine.Text}\n" +
                $"Discount ({discPct:0.0}%): -{txtDiscountAmount.Text}\n" +
                $"Final Payable Amount: {txtFinalAmount.Text}";

            lblFooterStatus.Text = $"Calculated fine: {txtFinalAmount.Text} for {days} overdue day(s).";
        }

        private void PerformFineCalculation()
        {
            int days = (int)numOverdueDays.Value;
            decimal rate = numFinePerDay.Value;
            decimal discPct = chkApplyDiscount.Checked ? numDiscountPercent.Value : 0m;

            var (totalFine, discountAmount, finalAmount) = LibraryStore.CalculateFineBreakdown(days, rate, discPct);
            CalculatedFinalAmount = finalAmount;

            txtTotalFine.Text = $"${totalFine:0.00}";
            txtDiscountAmount.Text = $"${discountAmount:0.00}";
            txtFinalAmount.Text = $"${finalAmount:0.00}";
        }

        private void chkApplyDiscount_CheckedChanged(object? sender, EventArgs e)
        {
            numDiscountPercent.Enabled = chkApplyDiscount.Checked;
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            numOverdueDays.Value = 0;
            numFinePerDay.Value = 1.50m;
            chkApplyDiscount.Checked = false;
            numDiscountPercent.Value = 10m;
            CalculatedFinalAmount = 0m;
            txtTotalFine.Text = "$0.00";
            txtDiscountAmount.Text = "$0.00";
            txtFinalAmount.Text = "$0.00";
            lblFormulaPreview.Text = "Calculator reset. Enter overdue days and click 'Calculate Fine'.";
            numOverdueDays.Focus();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            NavigationHelper.NavigateTo(NavPage.Dashboard, this);
        }

        private void lnkBackToBorrow_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            NavigationHelper.NavigateTo(NavPage.BorrowReturn, this);
        }
    }
}
