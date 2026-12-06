using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Forms
{
    partial class MembersManagementForm
    {
        private System.ComponentModel.IContainer components = null!;

        private Panel pnlBody = null!;
        private GroupBox grpMemberForm = null!;
        private Label lblMemberId = null!;
        private TextBox txtMemberId = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private Label lblPhone = null!;
        private TextBox txtPhone = null!;
        private Label lblEmail = null!;
        private TextBox txtEmail = null!;
        private GroupBox grpMembershipType = null!;
        private RadioButton rbStandard = null!;
        private RadioButton rbStudent = null!;
        private RadioButton rbFaculty = null!;
        private RadioButton rbPremium = null!;
        private GroupBox grpRegistrationStatus = null!;
        private CheckBox chkIsActive = null!;
        private CheckBox chkNotifications = null!;
        private Button btnRegisterMember = null!;
        private Button btnUpdateMember = null!;
        private Button btnDeleteMember = null!;
        private Button btnClearMember = null!;

        private Panel pnlMembersList = null!;
        private Label lblSearchMembers = null!;
        private TextBox txtSearchMembers = null!;
        private Button btnResetMemberSearch = null!;
        private CheckBox chkActiveOnlyFilter = null!;
        private ListView lvMembers = null!;
        private ColumnHeader colMemId = null!;
        private ColumnHeader colMemName = null!;
        private ColumnHeader colMemPhone = null!;
        private ColumnHeader colMemEmail = null!;
        private ColumnHeader colMemType = null!;
        private ColumnHeader colMemStatus = null!;
        private Label lblMemberSummary = null!;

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
            grpMemberForm = new GroupBox();
            btnClearMember = new Button();
            btnDeleteMember = new Button();
            btnUpdateMember = new Button();
            btnRegisterMember = new Button();
            grpRegistrationStatus = new GroupBox();
            chkNotifications = new CheckBox();
            chkIsActive = new CheckBox();
            grpMembershipType = new GroupBox();
            rbPremium = new RadioButton();
            rbFaculty = new RadioButton();
            rbStudent = new RadioButton();
            rbStandard = new RadioButton();
            txtEmail = new TextBox();
            lblEmail = new Label();
            txtPhone = new TextBox();
            lblPhone = new Label();
            txtFullName = new TextBox();
            lblFullName = new Label();
            txtMemberId = new TextBox();
            lblMemberId = new Label();

            pnlMembersList = new Panel();
            lblMemberSummary = new Label();
            lvMembers = new ListView();
            colMemId = new ColumnHeader();
            colMemName = new ColumnHeader();
            colMemPhone = new ColumnHeader();
            colMemEmail = new ColumnHeader();
            colMemType = new ColumnHeader();
            colMemStatus = new ColumnHeader();
            chkActiveOnlyFilter = new CheckBox();
            btnResetMemberSearch = new Button();
            txtSearchMembers = new TextBox();
            lblSearchMembers = new Label();

            pnlBody.SuspendLayout();
            grpMemberForm.SuspendLayout();
            grpRegistrationStatus.SuspendLayout();
            grpMembershipType.SuspendLayout();
            pnlMembersList.SuspendLayout();
            SuspendLayout();

            // pnlBody
            pnlBody.BackColor = Color.FromArgb(15, 23, 42);
            pnlBody.Controls.Add(pnlMembersList);
            pnlBody.Controls.Add(grpMemberForm);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(230, 68);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(990, 640);
            pnlBody.TabIndex = 3;

            // grpMemberForm
            grpMemberForm.Controls.Add(btnClearMember);
            grpMemberForm.Controls.Add(btnDeleteMember);
            grpMemberForm.Controls.Add(btnUpdateMember);
            grpMemberForm.Controls.Add(btnRegisterMember);
            grpMemberForm.Controls.Add(grpRegistrationStatus);
            grpMemberForm.Controls.Add(grpMembershipType);
            grpMemberForm.Controls.Add(txtEmail);
            grpMemberForm.Controls.Add(lblEmail);
            grpMemberForm.Controls.Add(txtPhone);
            grpMemberForm.Controls.Add(lblPhone);
            grpMemberForm.Controls.Add(txtFullName);
            grpMemberForm.Controls.Add(lblFullName);
            grpMemberForm.Controls.Add(txtMemberId);
            grpMemberForm.Controls.Add(lblMemberId);
            grpMemberForm.Location = new Point(20, 16);
            grpMemberForm.Name = "grpMemberForm";
            grpMemberForm.Size = new Size(372, 604);
            grpMemberForm.TabIndex = 0;
            grpMemberForm.TabStop = false;
            grpMemberForm.Text = "Member Registration Profile";

            lblMemberId.AutoSize = true;
            lblMemberId.Location = new Point(16, 30);
            lblMemberId.Name = "lblMemberId";
            lblMemberId.Text = "Member ID *";

            txtMemberId.Location = new Point(16, 50);
            txtMemberId.Name = "txtMemberId";
            txtMemberId.PlaceholderText = "e.g. MEM-206";
            txtMemberId.Size = new Size(338, 24);
            txtMemberId.TabIndex = 0;

            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(16, 84);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full Name *";

            txtFullName.Location = new Point(16, 104);
            txtFullName.Name = "txtFullName";
            txtFullName.PlaceholderText = "Member full name";
            txtFullName.Size = new Size(338, 24);
            txtFullName.TabIndex = 1;

            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(16, 138);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Phone Number *";

            txtPhone.Location = new Point(16, 158);
            txtPhone.Name = "txtPhone";
            txtPhone.PlaceholderText = "+1-555-0199";
            txtPhone.Size = new Size(338, 24);
            txtPhone.TabIndex = 2;

            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(16, 192);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email Address *";

            txtEmail.Location = new Point(16, 212);
            txtEmail.Name = "txtEmail";
            txtEmail.PlaceholderText = "member@university.edu";
            txtEmail.Size = new Size(338, 24);
            txtEmail.TabIndex = 3;

            // Membership Type RadioButtons
            grpMembershipType.Controls.Add(rbPremium);
            grpMembershipType.Controls.Add(rbFaculty);
            grpMembershipType.Controls.Add(rbStudent);
            grpMembershipType.Controls.Add(rbStandard);
            grpMembershipType.Location = new Point(16, 250);
            grpMembershipType.Name = "grpMembershipType";
            grpMembershipType.Size = new Size(338, 106);
            grpMembershipType.TabIndex = 4;
            grpMembershipType.TabStop = false;
            grpMembershipType.Text = "Membership Type";

            rbStandard.AutoSize = true;
            rbStandard.Checked = true;
            rbStandard.Location = new Point(16, 32);
            rbStandard.Name = "rbStandard";
            rbStandard.TabIndex = 0;
            rbStandard.TabStop = true;
            rbStandard.Text = "Standard";

            rbStudent.AutoSize = true;
            rbStudent.Location = new Point(170, 32);
            rbStudent.Name = "rbStudent";
            rbStudent.TabIndex = 1;
            rbStudent.Text = "Student";

            rbFaculty.AutoSize = true;
            rbFaculty.Location = new Point(16, 66);
            rbFaculty.Name = "rbFaculty";
            rbFaculty.TabIndex = 2;
            rbFaculty.Text = "Faculty";

            rbPremium.AutoSize = true;
            rbPremium.Location = new Point(170, 66);
            rbPremium.Name = "rbPremium";
            rbPremium.TabIndex = 3;
            rbPremium.Text = "Premium";

            // Registration Status CheckBoxes
            grpRegistrationStatus.Controls.Add(chkNotifications);
            grpRegistrationStatus.Controls.Add(chkIsActive);
            grpRegistrationStatus.Location = new Point(16, 368);
            grpRegistrationStatus.Name = "grpRegistrationStatus";
            grpRegistrationStatus.Size = new Size(338, 96);
            grpRegistrationStatus.TabIndex = 5;
            grpRegistrationStatus.TabStop = false;
            grpRegistrationStatus.Text = "Registration Status";

            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(16, 32);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.TabIndex = 0;
            chkIsActive.Text = "Active Membership (Allowed to borrow)";

            chkNotifications.AutoSize = true;
            chkNotifications.Checked = true;
            chkNotifications.CheckState = CheckState.Checked;
            chkNotifications.Location = new Point(16, 62);
            chkNotifications.Name = "chkNotifications";
            chkNotifications.TabIndex = 1;
            chkNotifications.Text = "Send Due-Date Email Reminders";

            // Action Buttons
            btnRegisterMember.Location = new Point(16, 484);
            btnRegisterMember.Name = "btnRegisterMember";
            btnRegisterMember.Size = new Size(162, 38);
            btnRegisterMember.TabIndex = 6;
            btnRegisterMember.Text = "Register Member";
            btnRegisterMember.Click += btnRegisterMember_Click;

            btnUpdateMember.Location = new Point(192, 484);
            btnUpdateMember.Name = "btnUpdateMember";
            btnUpdateMember.Size = new Size(162, 38);
            btnUpdateMember.TabIndex = 7;
            btnUpdateMember.Text = "Update Member";
            btnUpdateMember.Click += btnUpdateMember_Click;

            btnDeleteMember.Location = new Point(16, 532);
            btnDeleteMember.Name = "btnDeleteMember";
            btnDeleteMember.Size = new Size(162, 38);
            btnDeleteMember.TabIndex = 8;
            btnDeleteMember.Text = "Delete Member";
            btnDeleteMember.Click += btnDeleteMember_Click;

            btnClearMember.Location = new Point(192, 532);
            btnClearMember.Name = "btnClearMember";
            btnClearMember.Size = new Size(162, 38);
            btnClearMember.TabIndex = 9;
            btnClearMember.Text = "Clear / New";
            btnClearMember.Click += btnClearMember_Click;

            // pnlMembersList
            pnlMembersList.Controls.Add(lblMemberSummary);
            pnlMembersList.Controls.Add(lvMembers);
            pnlMembersList.Controls.Add(chkActiveOnlyFilter);
            pnlMembersList.Controls.Add(btnResetMemberSearch);
            pnlMembersList.Controls.Add(txtSearchMembers);
            pnlMembersList.Controls.Add(lblSearchMembers);
            pnlMembersList.Location = new Point(408, 16);
            pnlMembersList.Name = "pnlMembersList";
            pnlMembersList.Size = new Size(562, 604);
            pnlMembersList.TabIndex = 1;

            lblSearchMembers.AutoSize = true;
            lblSearchMembers.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearchMembers.ForeColor = Color.FromArgb(203, 213, 225);
            lblSearchMembers.Location = new Point(16, 16);
            lblSearchMembers.Name = "lblSearchMembers";
            lblSearchMembers.Text = "Search Members (ID, Name, Email, or Phone):";

            txtSearchMembers.Location = new Point(16, 38);
            txtSearchMembers.Name = "txtSearchMembers";
            txtSearchMembers.PlaceholderText = "Search registered members...";
            txtSearchMembers.Size = new Size(290, 24);
            txtSearchMembers.TabIndex = 0;
            txtSearchMembers.TextChanged += txtSearchMembers_TextChanged;

            btnResetMemberSearch.Location = new Point(316, 36);
            btnResetMemberSearch.Name = "btnResetMemberSearch";
            btnResetMemberSearch.Size = new Size(80, 28);
            btnResetMemberSearch.TabIndex = 1;
            btnResetMemberSearch.Text = "Reset";
            btnResetMemberSearch.Click += btnResetMemberSearch_Click;

            chkActiveOnlyFilter.AutoSize = true;
            chkActiveOnlyFilter.Location = new Point(410, 40);
            chkActiveOnlyFilter.Name = "chkActiveOnlyFilter";
            chkActiveOnlyFilter.TabIndex = 2;
            chkActiveOnlyFilter.Text = "Active Only";
            chkActiveOnlyFilter.CheckedChanged += chkActiveOnlyFilter_CheckedChanged;

            lvMembers.Columns.AddRange(new ColumnHeader[] { colMemId, colMemName, colMemPhone, colMemEmail, colMemType, colMemStatus });
            lvMembers.Location = new Point(16, 76);
            lvMembers.Name = "lvMembers";
            lvMembers.ShowGroups = true;
            lvMembers.Size = new Size(530, 486);
            lvMembers.TabIndex = 3;
            lvMembers.UseCompatibleStateImageBehavior = false;
            lvMembers.View = View.Details;
            lvMembers.SelectedIndexChanged += lvMembers_SelectedIndexChanged;

            colMemId.Text = "ID";
            colMemId.Width = 86;
            colMemName.Text = "Full Name";
            colMemName.Width = 126;
            colMemPhone.Text = "Phone";
            colMemPhone.Width = 96;
            colMemEmail.Text = "Email";
            colMemEmail.Width = 132;
            colMemType.Text = "Type";
            colMemType.Width = 74;
            colMemStatus.Text = "Status";
            colMemStatus.Width = 76;

            lblMemberSummary.AutoSize = true;
            lblMemberSummary.Font = new Font("Segoe UI", 8.5F);
            lblMemberSummary.ForeColor = Color.FromArgb(148, 163, 184);
            lblMemberSummary.Location = new Point(16, 572);
            lblMemberSummary.Name = "lblMemberSummary";
            lblMemberSummary.Text = "0 members";

            // MembersManagementForm
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Inherit;
            ClientSize = new Size(1220, 740);
            Controls.Add(pnlBody);
            Name = "MembersManagementForm";
            Text = "Members Management — Library Management System";
            Load += MembersManagementForm_Load;

            pnlBody.ResumeLayout(false);
            grpMemberForm.ResumeLayout(false);
            grpMemberForm.PerformLayout();
            grpRegistrationStatus.ResumeLayout(false);
            grpRegistrationStatus.PerformLayout();
            grpMembershipType.ResumeLayout(false);
            grpMembershipType.PerformLayout();
            pnlMembersList.ResumeLayout(false);
            pnlMembersList.PerformLayout();
            ResumeLayout(false);
        }
    }
}
