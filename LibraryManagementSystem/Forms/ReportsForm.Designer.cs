using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private Panel pnlToolbar = null!;
        private Label lblReportType = null!;
        private ComboBox cmbReportType = null!;
        private Label lblSortOrder = null!;
        private DomainUpDown dudSortOrder = null!;
        private CheckBox chkGroupByCategory = null!;
        private Button btnRefreshReport = null!;
        private LinkLabel lnkFineCalc = null!;

        private Panel pnlReportSurface = null!;
        private Label lblReportHeading = null!;
        private ListView lvReports = null!;
        private Label lblReportSummary = null!;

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
            pnlToolbar = new Panel();
            lnkFineCalc = new LinkLabel();
            btnRefreshReport = new Button();
            chkGroupByCategory = new CheckBox();
            dudSortOrder = new DomainUpDown();
            lblSortOrder = new Label();
            cmbReportType = new ComboBox();
            lblReportType = new Label();

            pnlReportSurface = new Panel();
            lblReportSummary = new Label();
            lvReports = new ListView();
            lblReportHeading = new Label();

            pnlBody.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlReportSurface.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlReportSurface);
            pnlBody.Controls.Add(pnlToolbar);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // pnlToolbar
            pnlToolbar.Controls.Add(lnkFineCalc);
            pnlToolbar.Controls.Add(btnRefreshReport);
            pnlToolbar.Controls.Add(chkGroupByCategory);
            pnlToolbar.Controls.Add(dudSortOrder);
            pnlToolbar.Controls.Add(lblSortOrder);
            pnlToolbar.Controls.Add(cmbReportType);
            pnlToolbar.Controls.Add(lblReportType);
            pnlToolbar.Location = new Point(20, 16);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(950, 76);
            pnlToolbar.TabIndex = 0;

            lblReportType.AutoSize = true;
            lblReportType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReportType.ForeColor = Color.FromArgb(203, 213, 225);
            lblReportType.Location = new Point(16, 12);
            lblReportType.Name = "lblReportType";
            lblReportType.Text = "Select Report:";

            cmbReportType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbReportType.Location = new Point(16, 34);
            cmbReportType.Name = "cmbReportType";
            cmbReportType.Size = new Size(220, 24);
            cmbReportType.TabIndex = 0;
            cmbReportType.SelectedIndexChanged += cmbReportType_SelectedIndexChanged;

            lblSortOrder.AutoSize = true;
            lblSortOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSortOrder.ForeColor = Color.FromArgb(203, 213, 225);
            lblSortOrder.Location = new Point(250, 12);
            lblSortOrder.Name = "lblSortOrder";
            lblSortOrder.Text = "Sort Order:";

            dudSortOrder.Location = new Point(250, 34);
            dudSortOrder.Name = "dudSortOrder";
            dudSortOrder.ReadOnly = true;
            dudSortOrder.Size = new Size(150, 24);
            dudSortOrder.TabIndex = 1;
            dudSortOrder.SelectedItemChanged += dudSortOrder_SelectedItemChanged;

            chkGroupByCategory.AutoSize = true;
            chkGroupByCategory.Checked = true;
            chkGroupByCategory.CheckState = CheckState.Checked;
            chkGroupByCategory.Location = new Point(416, 36);
            chkGroupByCategory.Name = "chkGroupByCategory";
            chkGroupByCategory.TabIndex = 2;
            chkGroupByCategory.Text = "Group Rows";
            chkGroupByCategory.CheckedChanged += chkGroupByCategory_CheckedChanged;

            btnRefreshReport.Location = new Point(560, 30);
            btnRefreshReport.Name = "btnRefreshReport";
            btnRefreshReport.Size = new Size(140, 32);
            btnRefreshReport.TabIndex = 3;
            btnRefreshReport.Text = "Refresh Report";
            btnRefreshReport.Click += btnRefreshReport_Click;

            lnkFineCalc.AutoSize = true;
            lnkFineCalc.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkFineCalc.LinkColor = Color.FromArgb(96, 165, 250);
            lnkFineCalc.Location = new Point(730, 38);
            lnkFineCalc.Name = "lnkFineCalc";
            lnkFineCalc.TabIndex = 4;
            lnkFineCalc.TabStop = true;
            lnkFineCalc.Text = "Fine Calculator ->";
            lnkFineCalc.LinkClicked += lnkFineCalc_LinkClicked;

            // pnlReportSurface
            pnlReportSurface.Controls.Add(lblReportSummary);
            pnlReportSurface.Controls.Add(lvReports);
            pnlReportSurface.Controls.Add(lblReportHeading);
            pnlReportSurface.Location = new Point(20, 106);
            pnlReportSurface.Name = "pnlReportSurface";
            pnlReportSurface.Size = new Size(950, 514);
            pnlReportSurface.TabIndex = 1;

            lblReportHeading.AutoSize = true;
            lblReportHeading.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblReportHeading.ForeColor = Color.FromArgb(248, 250, 252);
            lblReportHeading.Location = new Point(18, 16);
            lblReportHeading.Name = "lblReportHeading";
            lblReportHeading.Text = "All Books Report";

            lvReports.Location = new Point(18, 48);
            lvReports.Name = "lvReports";
            lvReports.ShowGroups = true;
            lvReports.Size = new Size(914, 424);
            lvReports.TabIndex = 0;
            lvReports.UseCompatibleStateImageBehavior = false;
            lvReports.View = View.Details;

            lblReportSummary.AutoSize = true;
            lblReportSummary.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblReportSummary.ForeColor = Color.FromArgb(96, 165, 250);
            lblReportSummary.Location = new Point(18, 482);
            lblReportSummary.Name = "lblReportSummary";
            lblReportSummary.Text = "Report summary";

            // ReportsForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "ReportsForm";
            Text = "Reports — Library Management System";
            Load += ReportsForm_Load;

            pnlBody.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlReportSurface.ResumeLayout(false);
            pnlReportSurface.PerformLayout();
            ResumeLayout(false);
        }
    }
}
