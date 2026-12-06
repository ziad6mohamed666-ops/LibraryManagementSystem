using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents a registered library member.
    /// </summary>
    public class Member
    {
        public string MemberId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public MembershipType MembershipType { get; set; } = MembershipType.Standard;
        public bool IsActive { get; set; } = true;
        public bool ReceiveNotifications { get; set; } = true;
        public DateTime RegisteredDate { get; set; } = DateTime.Today;

        public string RegistrationStatusText => IsActive ? "Active" : "Suspended";

        public override string ToString()
        {
            return $"{MemberId} - {FullName} ({MembershipType})";
        }
    }
}
