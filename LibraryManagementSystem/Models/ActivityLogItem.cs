using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents an entry in the dashboard's Recent Activities feed.
    /// </summary>
    public class ActivityLogItem
    {
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string ActionType { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
