using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class FineCalculatorForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private GroupBox grpInputs = null!;
        private Label lblOverdueDays = null!;
        private NumericUpDown numOverdueDays = null!;
        private Label lblFinePerDay = null!;
        private NumericUpDown numFinePerDay = null!;
        private CheckBox chkApplyDiscount = null!;
        private Label lblDiscountPercent = null!;
        private NumericUpDown numDiscountPercent = null!;
        private Button btnCalculate = null!;
        private Button btnReset = null!;
        private Button btnClose = null!;

        private GroupBox grpOutputs = null!;
        private Label lblTotalFine = null!;
        private TextBox txtTotalFine = null!;
        private Label lblDiscountAmount = null!;
        private TextBox txtDiscountAmount = null!;
        private Label lblFinalAmount = null!;
        private TextBox txtFinalAmount = null!;
        private Label lblFormulaPreview = null!;
        private LinkLabel lnkBackToBorrow = null!;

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
            grpInputs = new GroupBox();
            btnClose = new Button();
            btnReset = new Button();
            btnCalculate = new Button();
            numDiscountPercent = new NumericUpDown();
            lblDiscountPercent = new Label();
            chkApplyDiscount = new CheckBox();
            numFinePerDay = new NumericUpDown();
            lblFinePerDay = new Label();
            numOverdueDays = new NumericUpDown();
            lblOverdueDays = new Label();

            grpOutputs = new GroupBox();
            lnkBackToBorrow = new LinkLabel();
            lblFormulaPreview = new Label();
            txtFinalAmount = new TextBox();
            lblFinalAmount = new Label();
            txtDiscountAmount = new TextBox();
            lblDiscountAmount = new Label();
            txtTotalFine = new TextBox();
            lblTotalFine = new Label();

            pnlBody.SuspendLayout();
            grpInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numFinePerDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numOverdueDays).BeginInit();
            grpOutputs.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(grpOutputs);
            pnlBody.Controls.Add(grpInputs);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // grpInputs
            grpInputs.Controls.Add(btnClose);
            grpInputs.Controls.Add(btnReset);
            grpInputs.Controls.Add(btnCalculate);
            grpInputs.Controls.Add(numDiscountPercent);
            grpInputs.Controls.Add(lblDiscountPercent);
            grpInputs.Controls.Add(chkApplyDiscount);
            grpInputs.Controls.Add(numFinePerDay);
            grpInputs.Controls.Add(lblFinePerDay);
            grpInputs.Controls.Add(numOverdueDays);
            grpInputs.Controls.Add(lblOverdueDays);
            grpInputs.Location = new Point(36, 32);
            grpInputs.Name = "grpInputs";
            grpInputs.Size = new Size(444, 420);
            grpInputs.TabIndex = 0;
            grpInputs.TabStop = false;
            grpInputs.Text = "Fine Calculation Parameters";

            lblOverdueDays.AutoSize = true;
            lblOverdueDays.Location = new Point(24, 42);
            lblOverdueDays.Name = "lblOverdueDays";
            lblOverdueDays.Text = "Number of Overdue Days *";

            numOverdueDays.Location = new Point(24, 64);
            numOverdueDays.Maximum = 3650;
            numOverdueDays.Minimum = 0;
            numOverdueDays.Name = "numOverdueDays";
            numOverdueDays.Size = new Size(392, 24);
            numOverdueDays.TabIndex = 0;
            numOverdueDays.Value = 5;

            lblFinePerDay.AutoSize = true;
            lblFinePerDay.Location = new Point(24, 108);
            lblFinePerDay.Name = "lblFinePerDay";
            lblFinePerDay.Text = "Fine Per Day ($) *";

            numFinePerDay.DecimalPlaces = 2;
            numFinePerDay.Increment = 0.25m;
            numFinePerDay.Location = new Point(24, 130);
            numFinePerDay.Maximum = 100m;
            numFinePerDay.Minimum = 0m;
            numFinePerDay.Name = "numFinePerDay";
            numFinePerDay.Size = new Size(392, 24);
            numFinePerDay.TabIndex = 1;
            numFinePerDay.Value = 1.50m;

            chkApplyDiscount.AutoSize = true;
            chkApplyDiscount.Location = new Point(24, 178);
            chkApplyDiscount.Name = "chkApplyDiscount";
            chkApplyDiscount.TabIndex = 2;
            chkApplyDiscount.Text = "Apply Optional Member / Student Waiver Discount";
            chkApplyDiscount.CheckedChanged += chkApplyDiscount_CheckedChanged;

            lblDiscountPercent.AutoSize = true;
            lblDiscountPercent.Location = new Point(24, 214);
            lblDiscountPercent.Name = "lblDiscountPercent";
            lblDiscountPercent.Text = "Discount Percentage (%)";

            numDiscountPercent.DecimalPlaces = 1;
            numDiscountPercent.Enabled = false;
            numDiscountPercent.Increment = 5m;
            numDiscountPercent.Location = new Point(24, 236);
            numDiscountPercent.Maximum = 100m;
            numDiscountPercent.Minimum = 0m;
            numDiscountPercent.Name = "numDiscountPercent";
            numDiscountPercent.Size = new Size(392, 24);
            numDiscountPercent.TabIndex = 3;
            numDiscountPercent.Value = 10m;

            btnCalculate.Location = new Point(24, 294);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(392, 42);
            btnCalculate.TabIndex = 4;
            btnCalculate.Text = "Calculate Fine";

            btnReset.Location = new Point(24, 350);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(188, 38);
            btnReset.TabIndex = 5;
            btnReset.Text = "Reset Fields";
            btnReset.Click += btnReset_Click;

            btnClose.Location = new Point(228, 350);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(188, 38);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close Calculator";
            btnClose.Click += btnClose_Click;

            // grpOutputs
            grpOutputs.Controls.Add(lnkBackToBorrow);
            grpOutputs.Controls.Add(lblFormulaPreview);
            grpOutputs.Controls.Add(txtFinalAmount);
            grpOutputs.Controls.Add(lblFinalAmount);
            grpOutputs.Controls.Add(txtDiscountAmount);
            grpOutputs.Controls.Add(lblDiscountAmount);
            grpOutputs.Controls.Add(txtTotalFine);
            grpOutputs.Controls.Add(lblTotalFine);
            grpOutputs.Location = new Point(504, 32);
            grpOutputs.Name = "grpOutputs";
            grpOutputs.Size = new Size(444, 420);
            grpOutputs.TabIndex = 1;
            grpOutputs.TabStop = false;
            grpOutputs.Text = "Calculation Results (Read-Only)";

            lblTotalFine.AutoSize = true;
            lblTotalFine.Location = new Point(24, 42);
            lblTotalFine.Name = "lblTotalFine";
            lblTotalFine.Text = "Total Fine";

            txtTotalFine.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtTotalFine.Location = new Point(24, 64);
            txtTotalFine.Name = "txtTotalFine";
            txtTotalFine.ReadOnly = true;
            txtTotalFine.Size = new Size(392, 29);
            txtTotalFine.TabIndex = 0;

            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Location = new Point(24, 114);
            lblDiscountAmount.Name = "lblDiscountAmount";
            lblDiscountAmount.Text = "Discount Amount";

            txtDiscountAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            txtDiscountAmount.Location = new Point(24, 136);
            txtDiscountAmount.Name = "txtDiscountAmount";
            txtDiscountAmount.ReadOnly = true;
            txtDiscountAmount.Size = new Size(392, 29);
            txtDiscountAmount.TabIndex = 1;

            lblFinalAmount.AutoSize = true;
            lblFinalAmount.Location = new Point(24, 186);
            lblFinalAmount.Name = "lblFinalAmount";
            lblFinalAmount.Text = "Final Payable Amount";

            txtFinalAmount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            txtFinalAmount.Location = new Point(24, 208);
            txtFinalAmount.Name = "txtFinalAmount";
            txtFinalAmount.ReadOnly = true;
            txtFinalAmount.Size = new Size(392, 36);
            txtFinalAmount.TabIndex = 2;

            lblFormulaPreview.Font = new Font("Segoe UI", 9.5F);
            lblFormulaPreview.ForeColor = Color.FromArgb(148, 163, 184);
            lblFormulaPreview.Location = new Point(24, 270);
            lblFormulaPreview.Name = "lblFormulaPreview";
            lblFormulaPreview.Size = new Size(392, 72);
            lblFormulaPreview.TabIndex = 3;
            lblFormulaPreview.Text = "Click 'Calculate Fine' to compute the fine breakdown.";

            lnkBackToBorrow.AutoSize = true;
            lnkBackToBorrow.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkBackToBorrow.LinkColor = Color.FromArgb(96, 165, 250);
            lnkBackToBorrow.Location = new Point(24, 360);
            lnkBackToBorrow.Name = "lnkBackToBorrow";
            lnkBackToBorrow.TabIndex = 4;
            lnkBackToBorrow.TabStop = true;
            lnkBackToBorrow.Text = "Return to Borrow & Return Desk ->";
            lnkBackToBorrow.LinkClicked += lnkBackToBorrow_LinkClicked;

            // FineCalculatorForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "FineCalculatorForm";
            Text = "Fine Calculator — Library Management System";
            Load += FineCalculatorForm_Load;

            pnlBody.ResumeLayout(false);
            grpInputs.ResumeLayout(false);
            grpInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).EndInit();
            ((System.ComponentModel.ISupportInitialize)numFinePerDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numOverdueDays).EndInit();
            grpOutputs.ResumeLayout(false);
            grpOutputs.PerformLayout();
            ResumeLayout(false);
        }
    }
}
