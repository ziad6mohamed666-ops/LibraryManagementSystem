using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    public partial class MembersManagementForm : BaseLibraryForm
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedMemberId { get; private set; } = string.Empty;

        public MembersManagementForm()
            : base(NavPage.Members, "Members Directory", "Register, update, and manage member profiles and tiers")
        {
            InitializeComponent();
        }

        private void MembersManagementForm_Load(object? sender, EventArgs e)
        {
            pnlBody.BringToFront();

            ThemeHelper.ApplyRoundedCard(pnlMembersList);
            ThemeHelper.StyleGroupBox(grpMemberForm);
            ThemeHelper.StyleGroupBox(grpMembershipType);
            ThemeHelper.StyleGroupBox(grpRegistrationStatus);

            ThemeHelper.StyleTextBox(txtMemberId);
            ThemeHelper.StyleTextBox(txtFullName);
            ThemeHelper.StyleTextBox(txtPhone);
            ThemeHelper.StyleTextBox(txtEmail);
            ThemeHelper.StyleTextBox(txtSearchMembers);

            ThemeHelper.StyleRadioButton(rbStandard);
            ThemeHelper.StyleRadioButton(rbStudent);
            ThemeHelper.StyleRadioButton(rbFaculty);
            ThemeHelper.StyleRadioButton(rbPremium);

            ThemeHelper.StyleCheckBox(chkIsActive);
            ThemeHelper.StyleCheckBox(chkNotifications);
            ThemeHelper.StyleCheckBox(chkActiveOnlyFilter);

            ThemeHelper.StyleButton(btnRegisterMember, ButtonVariant.Primary);
            ThemeHelper.StyleButton(btnUpdateMember, ButtonVariant.Success);
            ThemeHelper.StyleButton(btnDeleteMember, ButtonVariant.Danger);
            ThemeHelper.StyleButton(btnClearMember, ButtonVariant.Secondary);
            ThemeHelper.StyleButton(btnResetMemberSearch, ButtonVariant.Secondary);

            ThemeHelper.ApplyDarkListView(lvMembers);

            RefreshView();
            ClearForm();
        }

        public override void RefreshView()
        {
            BindMembersListView();
        }

        private void BindMembersListView()
        {
            string query = txtSearchMembers.Text.Trim();
            bool activeOnly = chkActiveOnlyFilter.Checked;

            List<Member> filtered = LibraryStore.Members
                .Where(m => !activeOnly || m.IsActive)
                .Where(m => string.IsNullOrWhiteSpace(query) ||
                    m.MemberId.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    m.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    m.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    m.PhoneNumber.Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();

            lvMembers.BeginUpdate();
            lvMembers.Items.Clear();
            lvMembers.Groups.Clear();

            var groupMap = new Dictionary<MembershipType, ListViewGroup>();
            foreach (MembershipType type in Enum.GetValues<MembershipType>())
            {
                var grp = new ListViewGroup($"{type} Members", HorizontalAlignment.Left);
                lvMembers.Groups.Add(grp);
                groupMap[type] = grp;
            }

            foreach (Member m in filtered)
            {
                var item = new ListViewItem(m.MemberId)
                {
                    Tag = m,
                    Group = groupMap[m.MembershipType]
                };
                item.SubItems.Add(m.FullName);
                item.SubItems.Add(m.PhoneNumber);
                item.SubItems.Add(m.Email);
                item.SubItems.Add(m.MembershipType.ToString());
                item.SubItems.Add(m.RegistrationStatusText);
                lvMembers.Items.Add(item);
            }

            lvMembers.EndUpdate();

            int activeCount = filtered.Count(m => m.IsActive);
            lblMemberSummary.Text = $"Showing {filtered.Count} of {LibraryStore.Members.Count} members ({activeCount} active)";
        }

        private MembershipType GetSelectedMembershipType()
        {
            if (rbStudent.Checked) return MembershipType.Student;
            if (rbFaculty.Checked) return MembershipType.Faculty;
            if (rbPremium.Checked) return MembershipType.Premium;
            return MembershipType.Standard;
        }

        private void SetSelectedMembershipType(MembershipType type)
        {
            rbStandard.Checked = type == MembershipType.Standard;
            rbStudent.Checked = type == MembershipType.Student;
            rbFaculty.Checked = type == MembershipType.Faculty;
            rbPremium.Checked = type == MembershipType.Premium;
        }

        private string SuggestNextMemberId()
        {
            int num = 206;
            while (LibraryStore.Members.Any(m => m.MemberId.Equals($"MEM-{num}", StringComparison.OrdinalIgnoreCase)))
            {
                num++;
            }
            return $"MEM-{num}";
        }

        private void ClearForm()
        {
            SelectedMemberId = string.Empty;
            ThemeHelper.StyleTextBox(txtMemberId, isReadOnly: false);
            txtMemberId.Text = SuggestNextMemberId();
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            SetSelectedMembershipType(MembershipType.Standard);
            chkIsActive.Checked = true;
            chkNotifications.Checked = true;

            btnRegisterMember.Enabled = true;
            btnUpdateMember.Enabled = false;
            btnDeleteMember.Enabled = false;
            lvMembers.SelectedItems.Clear();
            txtFullName.Focus();
        }

        private bool TryBuildValidatedMember(out Member member)
        {
            member = new Member();

            if (!ValidationHelper.IsRequired(txtMemberId.Text, "Member ID", txtMemberId)) return false;
            if (!ValidationHelper.IsRequired(txtFullName.Text, "Full Name", txtFullName)) return false;
            if (!ValidationHelper.IsValidPhone(txtPhone.Text, txtPhone)) return false;
            if (!ValidationHelper.IsValidEmail(txtEmail.Text, txtEmail)) return false;

            member = new Member
            {
                MemberId = txtMemberId.Text.Trim().ToUpperInvariant(),
                FullName = txtFullName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                MembershipType = GetSelectedMembershipType(),
                IsActive = chkIsActive.Checked,
                ReceiveNotifications = chkNotifications.Checked
            };
            return true;
        }

        private void btnRegisterMember_Click(object? sender, EventArgs e)
        {
            if (!TryBuildValidatedMember(out Member member)) return;

            var (success, message) = LibraryStore.AddMember(member);
            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Duplicate Member ID");
                txtMemberId.Focus();
                return;
            }

            ValidationHelper.ShowSuccess(message, "Member Registered");
            BindMembersListView();
            ClearForm();
        }

        private void btnUpdateMember_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SelectedMemberId))
            {
                ValidationHelper.ShowWarning("Select a member from the directory to update.");
                return;
            }

            if (!TryBuildValidatedMember(out Member updated)) return;
            updated.MemberId = SelectedMemberId;

            var (success, message) = LibraryStore.UpdateMember(updated);
            if (!success)
            {
                ValidationHelper.ShowWarning(message, "Update Failed");
                return;
            }

            ValidationHelper.ShowSuccess(message, "Member Updated");
            BindMembersListView();
        }

        private void btnDeleteMember_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SelectedMemberId))
            {
                ValidationHelper.ShowWarning("Select a member to delete.");
                return;
            }

            if (!ValidationHelper.ConfirmAction($"Are you sure you want to delete member '{txtFullName.Text}' ({SelectedMemberId})?", "Confirm Member Deletion"))
                return;

            var (success, message) = LibraryStore.DeleteMember(SelectedMemberId);
            if (!success)
            {
                ValidationHelper.ShowError(message, "Cannot Delete Member");
                return;
            }

            ValidationHelper.ShowSuccess(message, "Member Deleted");
            BindMembersListView();
            ClearForm();
        }

        private void btnClearMember_Click(object? sender, EventArgs e)
        {
            ClearForm();
        }

        private void lvMembers_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lvMembers.SelectedItems.Count == 0 || lvMembers.SelectedItems[0].Tag is not Member m)
                return;

            SelectedMemberId = m.MemberId;
            ThemeHelper.StyleTextBox(txtMemberId, isReadOnly: true);
            txtMemberId.Text = m.MemberId;
            txtFullName.Text = m.FullName;
            txtPhone.Text = m.PhoneNumber;
            txtEmail.Text = m.Email;
            SetSelectedMembershipType(m.MembershipType);
            chkIsActive.Checked = m.IsActive;
            chkNotifications.Checked = m.ReceiveNotifications;

            btnRegisterMember.Enabled = false;
            btnUpdateMember.Enabled = true;
            btnDeleteMember.Enabled = true;
        }

        private void txtSearchMembers_TextChanged(object? sender, EventArgs e) => BindMembersListView();
        private void chkActiveOnlyFilter_CheckedChanged(object? sender, EventArgs e) => BindMembersListView();

        private void btnResetMemberSearch_Click(object? sender, EventArgs e)
        {
            txtSearchMembers.Clear();
            chkActiveOnlyFilter.Checked = false;
            BindMembersListView();
        }
    }
}
