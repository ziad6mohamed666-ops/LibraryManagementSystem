using System;

namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Represents a book record in the in-memory library catalog.
    /// </summary>
    public class Book
    {
        public string BookId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string Publisher { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Edition { get; set; } = "1st Edition";
        public int PublishYear { get; set; } = 2024;
        public int TotalCopies { get; set; } = 1;
        public int AvailableCopies { get; set; } = 1;
        public string CoverImagePath { get; set; } = string.Empty;

        /// <summary>
        /// Computes availability status dynamically from copy counts.
        /// </summary>
        public BookStatus Status
        {
            get
            {
                if (AvailableCopies <= 0)
                    return BookStatus.OutOfStock;
                if (AvailableCopies <= 2)
                    return BookStatus.Limited;
                return BookStatus.Available;
            }
        }

        public int BorrowedCopies => Math.Max(0, TotalCopies - AvailableCopies);

        public override string ToString()
        {
            return $"{BookId} - {Title} ({AvailableCopies}/{TotalCopies} available)";
        }
    }
}
