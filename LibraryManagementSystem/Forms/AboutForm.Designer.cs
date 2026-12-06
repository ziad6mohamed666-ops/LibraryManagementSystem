using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class AboutForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private Panel pnlHeaderCard = null!;
        private PictureBox picAboutLogo = null!;
        private Label lblAppName = null!;
        private Label lblAppDesc = null!;
        private Label lblSessionBanner = null!;
        private LinkLabel lnkBackDashboard = null!;
        private Panel pnlConceptMatrix = null!;
        private Label lblMatrixTitle = null!;
        private ListView lvConcepts = null!;
        private ColumnHeader colConcept = null!;
        private ColumnHeader colWhere = null!;
        private ColumnHeader colRole = null!;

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
            pnlHeaderCard = new Panel();
            lnkBackDashboard = new LinkLabel();
            lblSessionBanner = new Label();
            lblAppDesc = new Label();
            lblAppName = new Label();
            picAboutLogo = new PictureBox();

            pnlConceptMatrix = new Panel();
            lvConcepts = new ListView();
            colConcept = new ColumnHeader();
            colWhere = new ColumnHeader();
            colRole = new ColumnHeader();
            lblMatrixTitle = new Label();

            pnlBody.SuspendLayout();
            pnlHeaderCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAboutLogo).BeginInit();
            pnlConceptMatrix.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlConceptMatrix);
            pnlBody.Controls.Add(pnlHeaderCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // pnlHeaderCard
            pnlHeaderCard.Controls.Add(lnkBackDashboard);
            pnlHeaderCard.Controls.Add(lblSessionBanner);
            pnlHeaderCard.Controls.Add(lblAppDesc);
            pnlHeaderCard.Controls.Add(lblAppName);
            pnlHeaderCard.Controls.Add(picAboutLogo);
            pnlHeaderCard.Location = new Point(20, 16);
            pnlHeaderCard.Name = "pnlHeaderCard";
            pnlHeaderCard.Size = new Size(950, 134);
            pnlHeaderCard.TabIndex = 0;

            picAboutLogo.Location = new Point(22, 22);
            picAboutLogo.Name = "picAboutLogo";
            picAboutLogo.Size = new Size(84, 84);
            picAboutLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picAboutLogo.TabIndex = 0;
            picAboutLogo.TabStop = false;

            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppName.ForeColor = Color.FromArgb(248, 250, 252);
            lblAppName.Location = new Point(124, 18);
            lblAppName.Name = "lblAppName";
            lblAppName.Text = "Library Management System — Libra Pro Edition";

            lblAppDesc.Font = new Font("Segoe UI", 9.5F);
            lblAppDesc.ForeColor = Color.FromArgb(203, 213, 225);
            lblAppDesc.Location = new Point(124, 48);
            lblAppDesc.Name = "lblAppDesc";
            lblAppDesc.Size = new Size(790, 38);
            lblAppDesc.Text = "Multi-page C# Windows Forms Desktop Application built with standard .NET System.Windows.Forms and System.Drawing libraries, demonstrating all Windows Programming course concepts (Sections 1–5).";

            lblSessionBanner.AutoSize = true;
            lblSessionBanner.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSessionBanner.ForeColor = Color.FromArgb(245, 158, 11);
            lblSessionBanner.Location = new Point(124, 94);
            lblSessionBanner.Name = "lblSessionBanner";
            lblSessionBanner.Text = "Storage Mode: Shared In-Memory Collections (All changes reset when the application closes).";

            lnkBackDashboard.AutoSize = true;
            lnkBackDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lnkBackDashboard.LinkColor = Color.FromArgb(96, 165, 250);
            lnkBackDashboard.Location = new Point(792, 94);
            lnkBackDashboard.Name = "lnkBackDashboard";
            lnkBackDashboard.TabIndex = 1;
            lnkBackDashboard.TabStop = true;
            lnkBackDashboard.Text = "Back to Dashboard ->";
            lnkBackDashboard.LinkClicked += lnkBackDashboard_LinkClicked;

            // pnlConceptMatrix
            pnlConceptMatrix.Controls.Add(lvConcepts);
            pnlConceptMatrix.Controls.Add(lblMatrixTitle);
            pnlConceptMatrix.Location = new Point(20, 166);
            pnlConceptMatrix.Name = "pnlConceptMatrix";
            pnlConceptMatrix.Size = new Size(950, 454);
            pnlConceptMatrix.TabIndex = 1;

            lblMatrixTitle.AutoSize = true;
            lblMatrixTitle.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblMatrixTitle.ForeColor = Color.FromArgb(248, 250, 252);
            lblMatrixTitle.Location = new Point(18, 16);
            lblMatrixTitle.Name = "lblMatrixTitle";
            lblMatrixTitle.Text = "Windows Programming Course Concept Mapping (Sections 1–5)";

            lvConcepts.Columns.AddRange(new ColumnHeader[] { colConcept, colWhere, colRole });
            lvConcepts.Location = new Point(18, 48);
            lvConcepts.Name = "lvConcepts";
            lvConcepts.ShowGroups = true;
            lvConcepts.Size = new Size(914, 386);
            lvConcepts.TabIndex = 0;
            lvConcepts.UseCompatibleStateImageBehavior = false;
            lvConcepts.View = View.Details;

            colConcept.Text = "Course Concept / Control";
            colConcept.Width = 250;
            colWhere.Text = "Implemented In";
            colWhere.Width = 240;
            colRole.Text = "Practical Role in Application";
            colRole.Width = 415;

            // AboutForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "AboutForm";
            Text = "About — Library Management System";
            Load += AboutForm_Load;

            pnlBody.ResumeLayout(false);
            pnlHeaderCard.ResumeLayout(false);
            pnlHeaderCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAboutLogo).EndInit();
            pnlConceptMatrix.ResumeLayout(false);
            pnlConceptMatrix.PerformLayout();
            ResumeLayout(false);
        }
    }
}
