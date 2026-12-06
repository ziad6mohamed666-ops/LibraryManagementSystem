using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents a book borrowing and returning transaction.
    /// </summary>
    public class BorrowTransaction
    {
        public string TransactionId { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string BookId { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public DateTime BorrowDate { get; set; }
        public int DurationDays { get; set; }
        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public decimal DailyFineRate { get; set; } = 1.50m;
        public decimal FinePaid { get; set; }

        public bool IsReturned => ReturnDate.HasValue;

        /// <summary>
        /// Calculates overdue days relative to the return date or today.
        /// </summary>
        public int OverdueDays
        {
            get
            {
                DateTime effectiveDate = ReturnDate ?? DateTime.Today;
                int daysLate = (effectiveDate.Date - DueDate.Date).Days;
                return daysLate > 0 ? daysLate : 0;
            }
        }

        /// <summary>
        /// Calculates total fine based on overdue days and daily rate.
        /// </summary>
        public decimal CalculatedFine
        {
            get
            {
                if (IsReturned)
                    return FinePaid;
                return OverdueDays * DailyFineRate;
            }
        }

        public TransactionStatus Status
        {
            get
            {
                if (IsReturned)
                    return TransactionStatus.Returned;
                if (OverdueDays > 0)
                    return TransactionStatus.Overdue;
                return TransactionStatus.Active;
            }
        }
    }
}
