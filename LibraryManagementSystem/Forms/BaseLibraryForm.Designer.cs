using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class BaseLibraryForm
    {
        private System.ComponentModel.IContainer components = null!;

        protected Panel pnlSidebar = null!;
        protected Panel pnlBrand = null!;
        protected PictureBox picBrandLogo = null!;
        protected Label lblBrandTitle = null!;
        protected Label lblBrandSub = null!;
        protected Panel pnlNavButtons = null!;
        protected Button btnExitApp = null!;
        protected Panel pnlTopHeader = null!;
        protected Label lblPageTitle = null!;
        protected Label lblPageSubtitle = null!;
        protected Label lblMemoryNotice = null!;
        protected Panel pnlFooter = null!;
        protected Label lblFooterStatus = null!;
        protected LinkLabel lnkFooterCalculator = null!;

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
            pnlSidebar = new Panel();
            pnlBrand = new Panel();
            picBrandLogo = new PictureBox();
            lblBrandTitle = new Label();
            lblBrandSub = new Label();
            pnlNavButtons = new Panel();
            btnExitApp = new Button();
            pnlTopHeader = new Panel();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            lblMemoryNotice = new Label();
            pnlFooter = new Panel();
            lblFooterStatus = new Label();
            lnkFooterCalculator = new LinkLabel();

            pnlSidebar.SuspendLayout();
            pnlBrand.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).BeginInit();
            pnlTopHeader.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // pnlSidebar
            pnlSidebar.BackColor = Color.FromArgb(11, 18, 32);
            pnlSidebar.Controls.Add(pnlNavButtons);
            pnlSidebar.Controls.Add(btnExitApp);
            pnlSidebar.Controls.Add(pnlBrand);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Padding = new Padding(12, 12, 12, 12);
            pnlSidebar.Size = new Size(230, 740);
            pnlSidebar.TabIndex = 0;

            // pnlBrand
            pnlBrand.Dock = DockStyle.Top;
            pnlBrand.Location = new Point(12, 12);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Size = new Size(206, 72);
            pnlBrand.TabIndex = 0;

            // picBrandLogo
            picBrandLogo.Location = new Point(4, 10);
            picBrandLogo.Name = "picBrandLogo";
            picBrandLogo.Size = new Size(44, 44);
            picBrandLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picBrandLogo.TabIndex = 0;
            picBrandLogo.TabStop = false;

            // lblBrandTitle
            lblBrandTitle.AutoSize = true;
            lblBrandTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrandTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblBrandTitle.Location = new Point(56, 10);
            lblBrandTitle.Name = "lblBrandTitle";
            lblBrandTitle.Size = new Size(112, 23);
            lblBrandTitle.TabIndex = 1;
            lblBrandTitle.Text = "LIBRA PRO";

            // lblBrandSub
            lblBrandSub.AutoSize = true;
            lblBrandSub.Font = new Font("Segoe UI", 8.5F);
            lblBrandSub.ForeColor = Color.FromArgb(148, 163, 184);
            lblBrandSub.Location = new Point(57, 35);
            lblBrandSub.Name = "lblBrandSub";
            lblBrandSub.Size = new Size(115, 15);
            lblBrandSub.TabIndex = 2;
            lblBrandSub.Text = "Library Suite v1.0";

            pnlBrand.Controls.Add(lblBrandSub);
            pnlBrand.Controls.Add(lblBrandTitle);
            pnlBrand.Controls.Add(picBrandLogo);

            // pnlNavButtons
            pnlNavButtons.Dock = DockStyle.Fill;
            pnlNavButtons.Location = new Point(12, 84);
            pnlNavButtons.Name = "pnlNavButtons";
            pnlNavButtons.Padding = new Padding(0, 8, 0, 8);
            pnlNavButtons.Size = new Size(206, 602);
            pnlNavButtons.TabIndex = 1;

            // btnExitApp
            btnExitApp.Dock = DockStyle.Bottom;
            btnExitApp.Location = new Point(12, 686);
            btnExitApp.Name = "btnExitApp";
            btnExitApp.Size = new Size(206, 42);
            btnExitApp.TabIndex = 2;
            btnExitApp.Text = "Exit Application";
            btnExitApp.UseVisualStyleBackColor = false;
            btnExitApp.Click += btnExitApp_Click;

            // pnlTopHeader
            pnlTopHeader.BackColor = Color.FromArgb(17, 25, 42);
            pnlTopHeader.Controls.Add(lblMemoryNotice);
            pnlTopHeader.Controls.Add(lblPageSubtitle);
            pnlTopHeader.Controls.Add(lblPageTitle);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Location = new Point(230, 0);
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Padding = new Padding(24, 10, 24, 10);
            pnlTopHeader.Size = new Size(990, 68);
            pnlTopHeader.TabIndex = 1;

            // lblPageTitle
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblPageTitle.Location = new Point(24, 9);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(190, 28);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "Library Dashboard";

            // lblPageSubtitle
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F);
            lblPageSubtitle.ForeColor = Color.FromArgb(148, 163, 184);
            lblPageSubtitle.Location = new Point(26, 40);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(260, 15);
            lblPageSubtitle.TabIndex = 1;
            lblPageSubtitle.Text = "Central catalog, circulation, and analytics";

            // lblMemoryNotice
            lblMemoryNotice.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblMemoryNotice.AutoSize = true;
            lblMemoryNotice.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblMemoryNotice.ForeColor = Color.FromArgb(96, 165, 250);
            lblMemoryNotice.Location = new Point(718, 24);
            lblMemoryNotice.Name = "lblMemoryNotice";
            lblMemoryNotice.Size = new Size(250, 15);
            lblMemoryNotice.TabIndex = 2;
            lblMemoryNotice.Text = "In-Memory Session (Resets on close)";

            // pnlFooter
            pnlFooter.BackColor = Color.FromArgb(11, 18, 32);
            pnlFooter.Controls.Add(lnkFooterCalculator);
            pnlFooter.Controls.Add(lblFooterStatus);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(230, 708);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Padding = new Padding(24, 6, 24, 6);
            pnlFooter.Size = new Size(990, 32);
            pnlFooter.TabIndex = 2;

            // lblFooterStatus
            lblFooterStatus.AutoSize = true;
            lblFooterStatus.Font = new Font("Segoe UI", 8.5F);
            lblFooterStatus.ForeColor = Color.FromArgb(148, 163, 184);
            lblFooterStatus.Location = new Point(24, 8);
            lblFooterStatus.Name = "lblFooterStatus";
            lblFooterStatus.Size = new Size(210, 15);
            lblFooterStatus.TabIndex = 0;
            lblFooterStatus.Text = "Ready — Shared library store active";

            // lnkFooterCalculator
            lnkFooterCalculator.ActiveLinkColor = Color.FromArgb(147, 197, 253);
            lnkFooterCalculator.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lnkFooterCalculator.AutoSize = true;
            lnkFooterCalculator.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lnkFooterCalculator.LinkColor = Color.FromArgb(96, 165, 250);
            lnkFooterCalculator.Location = new Point(840, 8);
            lnkFooterCalculator.Name = "lnkFooterCalculator";
            lnkFooterCalculator.Size = new Size(125, 15);
            lnkFooterCalculator.TabIndex = 1;
            lnkFooterCalculator.TabStop = true;
            lnkFooterCalculator.Text = "Open Fine Calculator";
            lnkFooterCalculator.LinkClicked += lnkFooterCalculator_LinkClicked;

            // BaseLibraryForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlFooter);
            Controls.Add(pnlTopHeader);
            Controls.Add(pnlSidebar);
            ForeColor = Color.FromArgb(248, 250, 252);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "BaseLibraryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Library Management System";
            Load += BaseLibraryForm_Load;
            FormClosing += BaseLibraryForm_FormClosing;

            pnlSidebar.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            pnlBrand.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandLogo).EndInit();
            pnlTopHeader.ResumeLayout(false);
            pnlTopHeader.PerformLayout();
            pnlFooter.ResumeLayout(false);
            pnlFooter.PerformLayout();
            ResumeLayout(false);
        }
    }
}
