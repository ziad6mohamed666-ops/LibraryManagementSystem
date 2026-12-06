namespace LibraryManagementSystem.Models
{
    /// <summary>
    /// Identifies each navigation page in the application sidebar.
    /// </summary>
    public enum NavPage
    {
        Dashboard,
        Books,
        Members,
        BorrowReturn,
        Categories,
        Reports,
        FineCalculator,
        About
    }

    /// <summary>
    /// Represents a member's library membership tier.
    /// </summary>
    public enum MembershipType
    {
        Standard,
        Student,
        Faculty,
        Premium
    }

    /// <summary>
    /// Availability state derived from a book's available copies.
    /// </summary>
    public enum BookStatus
    {
        Available,
        Limited,
        OutOfStock
    }

    /// <summary>
    /// Lifecycle state of a borrowing transaction.
    /// </summary>
    public enum TransactionStatus
    {
        Active,
        Returned,
        Overdue
    }
}
