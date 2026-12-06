using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace LibraryManagementSystem.Helpers
{
    /// <summary>
    /// Centralized validation and MessageBox notification helpers.
    /// </summary>
    public static class ValidationHelper
    {
        public static bool IsRequired(string? value, string fieldName, Control? focusControl = null)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return true;

            ShowWarning($"{fieldName} is required and cannot be empty.");
            focusControl?.Focus();
            return false;
        }

        public static bool IsValidEmail(string? email, Control? focusControl = null)
        {
            if (!string.IsNullOrWhiteSpace(email) &&
                Regex.IsMatch(email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                return true;
            }

            ShowWarning("Please enter a valid email address (for example: name@domain.com).");
            focusControl?.Focus();
            return false;
        }

        public static bool IsValidPhone(string? phone, Control? focusControl = null)
        {
            if (!string.IsNullOrWhiteSpace(phone) &&
                Regex.IsMatch(phone.Trim(), @"^[+\d\s\-()]{7,20}$"))
            {
                return true;
            }

            ShowWarning("Please enter a valid phone number (7 to 20 digits/symbols).");
            focusControl?.Focus();
            return false;
        }

        public static void ShowSuccess(string message, string title = "Success")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message, string title = "Validation Notice")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowError(string message, string title = "Operation Error")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool ConfirmAction(string message, string title = "Confirm Action")
        {
            DialogResult result = MessageBox.Show(
                message,
                title,
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            return result == DialogResult.Yes;
        }
    }
}
