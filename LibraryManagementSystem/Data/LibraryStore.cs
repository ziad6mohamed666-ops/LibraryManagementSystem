using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    /// <summary>
    /// Delegate used to notify open forms whenever shared in-memory data changes.
    /// Demonstrates Section 4 custom delegates and multi-handler event subscriptions.
    /// </summary>
    public delegate void LibraryDataChangedHandler(string sourceArea, string summaryMessage);

    /// <summary>
    /// Delegate used to broadcast newly recorded activity log entries.
    /// </summary>
    public delegate void ActivityLoggedHandler(ActivityLogItem activity);

    /// <summary>
    /// Snapshot of aggregated dashboard metrics.
    /// </summary>
    public class DashboardStats
    {
        public int UniqueTitles { get; set; }
        public int TotalBooks { get; set; }
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int AvailableBooks { get; set; }
        public int BorrowedBooks { get; set; }
        public int OverdueBooks { get; set; }
        public decimal TotalOutstandingFines { get; set; }
    }

    /// <summary>
    /// Central in-memory data store shared across all forms.
    /// NOTE: All data is stored in memory only and resets when the application closes.
    /// </summary>
    public static class LibraryStore
    {
        public static List<Book> Books { get; } = new List<Book>();
        public static List<Member> Members { get; } = new List<Member>();
        public static List<BorrowTransaction> Transactions { get; } = new List<BorrowTransaction>();
        public static List<CategoryItem> Categories { get; } = new List<CategoryItem>();
        public static List<ActivityLogItem> Activities { get; } = new List<ActivityLogItem>();

        public static event LibraryDataChangedHandler? DataChanged;
        public static event ActivityLoggedHandler? ActivityLogged;

        private static bool _initialized;
        private static int _nextTransactionNumber = 1005;
        private static int _nextCategoryNumber = 200;

        static LibraryStore()
        {
            InitializeSeedData();
        }

        public static void EnsureInitialized()
        {
            if (!_initialized)
            {
                InitializeSeedData();
            }
        }

        private static string GetCoverPath(string fileName)
        {
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Covers", fileName);
        }

        /// <summary>
        /// Populates realistic sample data for demonstration while keeping math consistent.
        /// </summary>
        public static void InitializeSeedData()
        {
            if (_initialized) return;
            _initialized = true;

            Categories.Clear();
            Books.Clear();
            Members.Clear();
            Transactions.Clear();
            Activities.Clear();

            // 1. Hierarchical Categories
            Categories.AddRange(new[]
            {
                new CategoryItem { Id = "CAT-ROOT", Name = "All Categories", ParentId = null, IconKey = "library", Description = "Root library taxonomy" },

                new CategoryItem { Id = "CAT-CS", Name = "Computer Science", ParentId = "CAT-ROOT", IconKey = "tech", Description = "Software engineering, algorithms, and computing" },
                new CategoryItem { Id = "CAT-PROG", Name = "Programming & C#", ParentId = "CAT-CS", IconKey = "code", Description = "Object-oriented design and desktop development" },
                new CategoryItem { Id = "CAT-DB", Name = "Databases & Systems", ParentId = "CAT-CS", IconKey = "database", Description = "Relational theory, storage, and distributed systems" },
                new CategoryItem { Id = "CAT-AI", Name = "Artificial Intelligence", ParentId = "CAT-CS", IconKey = "ai", Description = "Machine learning and intelligent systems" },

                new CategoryItem { Id = "CAT-SCI", Name = "Science & Math", ParentId = "CAT-ROOT", IconKey = "science", Description = "Pure and applied sciences" },
                new CategoryItem { Id = "CAT-MATH", Name = "Mathematics", ParentId = "CAT-SCI", IconKey = "math", Description = "Calculus, linear algebra, and discrete math" },
                new CategoryItem { Id = "CAT-PHYS", Name = "Physics", ParentId = "CAT-SCI", IconKey = "science", Description = "Classical mechanics and modern physics" },

                new CategoryItem { Id = "CAT-LIT", Name = "Literature & Arts", ParentId = "CAT-ROOT", IconKey = "book", Description = "World fiction, classics, and creative arts" },
                new CategoryItem { Id = "CAT-FICT", Name = "Modern Fiction", ParentId = "CAT-LIT", IconKey = "book", Description = "Contemporary novels and short stories" },
                new CategoryItem { Id = "CAT-HIST", Name = "History & Philosophy", ParentId = "CAT-LIT", IconKey = "history", Description = "Civilizations, essays, and critical thought" },

                new CategoryItem { Id = "CAT-BUS", Name = "Business & Management", ParentId = "CAT-ROOT", IconKey = "business", Description = "Leadership, economics, and operations" }
            });

            // 2. Sample Books (AvailableCopies matches TotalCopies minus active/overdue loans below)
            Books.AddRange(new[]
            {
                new Book
                {
                    BookId = "BK-101",
                    Title = "Clean Code Principles",
                    Author = "Robert C. Martin",
                    Publisher = "Prentice Hall",
                    Category = "Programming & C#",
                    Edition = "1st Edition",
                    PublishYear = 2021,
                    TotalCopies = 5,
                    AvailableCopies = 4, // 1 active loan (TX-1001)
                    CoverImagePath = GetCoverPath("cover_cleancode.png")
                },
                new Book
                {
                    BookId = "BK-102",
                    Title = "C# Windows Forms Mastery",
                    Author = "Daniel Foster",
                    Publisher = "TechPress Academic",
                    Category = "Programming & C#",
                    Edition = "3rd Edition",
                    PublishYear = 2024,
                    TotalCopies = 4,
                    AvailableCopies = 3, // 1 overdue loan (TX-1002)
                    CoverImagePath = GetCoverPath("cover_csharp.png")
                },
                new Book
                {
                    BookId = "BK-103",
                    Title = "Database System Concepts",
                    Author = "Abraham Silberschatz",
                    Publisher = "McGraw-Hill",
                    Category = "Databases & Systems",
                    Edition = "Revised Edition",
                    PublishYear = 2022,
                    TotalCopies = 3,
                    AvailableCopies = 2, // 1 overdue loan (TX-1003)
                    CoverImagePath = GetCoverPath("cover_database.png")
                },
                new Book
                {
                    BookId = "BK-104",
                    Title = "Applied Machine Intelligence",
                    Author = "Elena Rostova",
                    Publisher = "MIT Press",
                    Category = "Artificial Intelligence",
                    Edition = "2nd Edition",
                    PublishYear = 2025,
                    TotalCopies = 3,
                    AvailableCopies = 3,
                    CoverImagePath = GetCoverPath("cover_ai.png")
                },
                new Book
                {
                    BookId = "BK-105",
                    Title = "Discrete Mathematics & Logic",
                    Author = "Kenneth Rosen",
                    Publisher = "Pearson Education",
                    Category = "Mathematics",
                    Edition = "2nd Edition",
                    PublishYear = 2020,
                    TotalCopies = 6,
                    AvailableCopies = 6,
                    CoverImagePath = GetCoverPath("cover_math.png")
                },
                new Book
                {
                    BookId = "BK-106",
                    Title = "Foundations of Modern Physics",
                    Author = "Arthur Vance",
                    Publisher = "Oxford University Press",
                    Category = "Physics",
                    Edition = "1st Edition",
                    PublishYear = 2019,
                    TotalCopies = 2,
                    AvailableCopies = 2,
                    CoverImagePath = GetCoverPath("cover_physics.png")
                },
                new Book
                {
                    BookId = "BK-107",
                    Title = "The Midnight Library Archive",
                    Author = "Clara Henderson",
                    Publisher = "Penguin Classics",
                    Category = "Modern Fiction",
                    Edition = "Collector's Edition",
                    PublishYear = 2023,
                    TotalCopies = 4,
                    AvailableCopies = 4,
                    CoverImagePath = GetCoverPath("cover_fiction.png")
                },
                new Book
                {
                    BookId = "BK-108",
                    Title = "Strategic Operations Handbook",
                    Author = "Marcus Sterling",
                    Publisher = "Harvard Business Review",
                    Category = "Business & Management",
                    Edition = "2nd Edition",
                    PublishYear = 2024,
                    TotalCopies = 3,
                    AvailableCopies = 3,
                    CoverImagePath = GetCoverPath("cover_business.png")
                }
            });

            // 3. Sample Members
            Members.AddRange(new[]
            {
                new Member
                {
                    MemberId = "MEM-201",
                    FullName = "Amina Al-Mansoor",
                    PhoneNumber = "+1-555-0142",
                    Email = "amina.mansoor@university.edu",
                    MembershipType = MembershipType.Student,
                    IsActive = true,
                    ReceiveNotifications = true,
                    RegisteredDate = DateTime.Today.AddMonths(-6)
                },
                new Member
                {
                    MemberId = "MEM-202",
                    FullName = "Dr. Samuel Wright",
                    PhoneNumber = "+1-555-0188",
                    Email = "s.wright@university.edu",
                    MembershipType = MembershipType.Faculty,
                    IsActive = true,
                    ReceiveNotifications = true,
                    RegisteredDate = DateTime.Today.AddYears(-1)
                },
                new Member
                {
                    MemberId = "MEM-203",
                    FullName = "Layla Hassan",
                    PhoneNumber = "+1-555-0194",
                    Email = "layla.hassan@mail.com",
                    MembershipType = MembershipType.Premium,
                    IsActive = true,
                    ReceiveNotifications = true,
                    RegisteredDate = DateTime.Today.AddMonths(-3)
                },
                new Member
                {
                    MemberId = "MEM-204",
                    FullName = "Omar Khalid",
                    PhoneNumber = "+1-555-0117",
                    Email = "omar.khalid@mail.com",
                    MembershipType = MembershipType.Standard,
                    IsActive = true,
                    ReceiveNotifications = false,
                    RegisteredDate = DateTime.Today.AddMonths(-2)
                },
                new Member
                {
                    MemberId = "MEM-205",
                    FullName = "Sophia Chen",
                    PhoneNumber = "+1-555-0165",
                    Email = "sophia.chen@university.edu",
                    MembershipType = MembershipType.Student,
                    IsActive = false,
                    ReceiveNotifications = true,
                    RegisteredDate = DateTime.Today.AddMonths(-8)
                }
            });

            // 4. Sample Borrowing Transactions (1 Active, 2 Overdue, 1 Returned)
            Transactions.AddRange(new[]
            {
                new BorrowTransaction
                {
                    TransactionId = "TX-1001",
                    MemberId = "MEM-201",
                    MemberName = "Amina Al-Mansoor",
                    BookId = "BK-101",
                    BookTitle = "Clean Code Principles",
                    BorrowDate = DateTime.Today.AddDays(-5),
                    DurationDays = 14,
                    DueDate = DateTime.Today.AddDays(9),
                    DailyFineRate = 1.50m
                },
                new BorrowTransaction
                {
                    TransactionId = "TX-1002",
                    MemberId = "MEM-203",
                    MemberName = "Layla Hassan",
                    BookId = "BK-102",
                    BookTitle = "C# Windows Forms Mastery",
                    BorrowDate = DateTime.Today.AddDays(-19),
                    DurationDays = 14,
                    DueDate = DateTime.Today.AddDays(-5), // 5 days overdue -> $7.50
                    DailyFineRate = 1.50m
                },
                new BorrowTransaction
                {
                    TransactionId = "TX-1003",
                    MemberId = "MEM-204",
                    MemberName = "Omar Khalid",
                    BookId = "BK-103",
                    BookTitle = "Database System Concepts",
                    BorrowDate = DateTime.Today.AddDays(-25),
                    DurationDays = 14,
                    DueDate = DateTime.Today.AddDays(-11), // 11 days overdue -> $16.50
                    DailyFineRate = 1.50m
                },
                new BorrowTransaction
                {
                    TransactionId = "TX-1004",
                    MemberId = "MEM-202",
                    MemberName = "Dr. Samuel Wright",
                    BookId = "BK-105",
                    BookTitle = "Discrete Mathematics & Logic",
                    BorrowDate = DateTime.Today.AddDays(-18),
                    DurationDays = 14,
                    DueDate = DateTime.Today.AddDays(-4),
                    ReturnDate = DateTime.Today.AddDays(-5),
                    DailyFineRate = 1.50m,
                    FinePaid = 0m
                }
            });

            // 5. Recent Activities
            Activities.AddRange(new[]
            {
                new ActivityLogItem
                {
                    Timestamp = DateTime.Now.AddMinutes(-45),
                    ActionType = "Borrow",
                    Description = "Amina Al-Mansoor borrowed 'Clean Code Principles' (BK-101)"
                },
                new ActivityLogItem
                {
                    Timestamp = DateTime.Now.AddHours(-2),
                    ActionType = "Return",
                    Description = "Dr. Samuel Wright returned 'Discrete Mathematics & Logic' on time"
                },
                new ActivityLogItem
                {
                    Timestamp = DateTime.Now.AddHours(-4),
                    ActionType = "Overdue Alert",
                    Description = "TX-1003 ('Database System Concepts') is 11 days overdue ($16.50 fine)"
                },
                new ActivityLogItem
                {
                    Timestamp = DateTime.Now.AddDays(-1),
                    ActionType = "Catalog",
                    Description = "Added 'Applied Machine Intelligence' (3 copies) to Artificial Intelligence"
                }
            });
        }

        public static DashboardStats GetDashboardStats()
        {
            return new DashboardStats
            {
                UniqueTitles = Books.Count,
                TotalBooks = Books.Sum(b => b.TotalCopies),
                TotalMembers = Members.Count,
                ActiveMembers = Members.Count(m => m.IsActive),
                AvailableBooks = Books.Sum(b => b.AvailableCopies),
                BorrowedBooks = Books.Sum(b => b.BorrowedCopies),
                OverdueBooks = Transactions.Count(t => t.Status == TransactionStatus.Overdue),
                TotalOutstandingFines = Transactions
                    .Where(t => !t.IsReturned && t.OverdueDays > 0)
                    .Sum(t => t.CalculatedFine)
            };
        }

        public static void LogActivity(string actionType, string description)
        {
            var item = new ActivityLogItem
            {
                Timestamp = DateTime.Now,
                ActionType = actionType,
                Description = description
            };
            Activities.Insert(0, item);
            if (Activities.Count > 50)
            {
                Activities.RemoveAt(Activities.Count - 1);
            }
            ActivityLogged?.Invoke(item);
        }

        private static void NotifyDataChanged(string sourceArea, string summaryMessage)
        {
            DataChanged?.Invoke(sourceArea, summaryMessage);
        }

        #region Book Operations

        public static (bool Success, string Message) AddBook(Book book)
        {
            string id = book.BookId.Trim().ToUpperInvariant();
            if (Books.Any(b => b.BookId.Equals(id, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, $"Book ID '{id}' already exists. Please use a unique Book ID.");
            }
            if (book.AvailableCopies > book.TotalCopies)
            {
                return (false, "Available copies cannot exceed total quantity.");
            }

            book.BookId = id;
            Books.Add(book);
            LogActivity("Book Added", $"Added '{book.Title}' ({book.BookId}) - {book.TotalCopies} copies");
            NotifyDataChanged("Books", $"Added book {book.BookId}");
            return (true, $"Book '{book.Title}' added successfully.");
        }

        public static (bool Success, string Message) UpdateBook(Book updated)
        {
            Book? existing = Books.FirstOrDefault(b => b.BookId.Equals(updated.BookId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return (false, "Selected book record was not found.");
            }
            if (updated.AvailableCopies > updated.TotalCopies)
            {
                return (false, "Available copies cannot exceed total quantity.");
            }

            int activeLoans = Transactions.Count(t => !t.IsReturned && t.BookId.Equals(existing.BookId, StringComparison.OrdinalIgnoreCase));
            if (updated.TotalCopies - updated.AvailableCopies < activeLoans)
            {
                return (false, $"There are currently {activeLoans} active borrowed copies of this book. Adjust total or available copies accordingly.");
            }

            existing.Title = updated.Title;
            existing.Author = updated.Author;
            existing.Publisher = updated.Publisher;
            existing.Category = updated.Category;
            existing.Edition = updated.Edition;
            existing.PublishYear = updated.PublishYear;
            existing.TotalCopies = updated.TotalCopies;
            existing.AvailableCopies = updated.AvailableCopies;
            existing.CoverImagePath = updated.CoverImagePath;

            // Keep open transaction titles synced
            foreach (var tx in Transactions.Where(t => t.BookId.Equals(existing.BookId, StringComparison.OrdinalIgnoreCase)))
            {
                tx.BookTitle = existing.Title;
            }

            LogActivity("Book Updated", $"Updated '{existing.Title}' ({existing.BookId})");
            NotifyDataChanged("Books", $"Updated book {existing.BookId}");
            return (true, $"Book '{existing.Title}' updated successfully.");
        }

        public static (bool Success, string Message) DeleteBook(string bookId)
        {
            Book? existing = Books.FirstOrDefault(b => b.BookId.Equals(bookId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return (false, "Book not found.");
            }

            bool hasActiveLoans = Transactions.Any(t => !t.IsReturned && t.BookId.Equals(bookId, StringComparison.OrdinalIgnoreCase));
            if (hasActiveLoans)
            {
                return (false, "Cannot delete a book that currently has active borrowed copies.");
            }

            Books.Remove(existing);
            LogActivity("Book Deleted", $"Removed '{existing.Title}' ({existing.BookId})");
            NotifyDataChanged("Books", $"Deleted book {existing.BookId}");
            return (true, $"Book '{existing.Title}' was deleted.");
        }

        #endregion

        #region Member Operations

        public static (bool Success, string Message) AddMember(Member member)
        {
            string id = member.MemberId.Trim().ToUpperInvariant();
            if (Members.Any(m => m.MemberId.Equals(id, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, $"Member ID '{id}' already exists.");
            }

            member.MemberId = id;
            Members.Add(member);
            LogActivity("Member Registered", $"Registered {member.FullName} ({member.MemberId}, {member.MembershipType})");
            NotifyDataChanged("Members", $"Registered member {member.MemberId}");
            return (true, $"Member '{member.FullName}' registered successfully.");
        }

        public static (bool Success, string Message) UpdateMember(Member updated)
        {
            Member? existing = Members.FirstOrDefault(m => m.MemberId.Equals(updated.MemberId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return (false, "Member record not found.");
            }

            existing.FullName = updated.FullName;
            existing.PhoneNumber = updated.PhoneNumber;
            existing.Email = updated.Email;
            existing.MembershipType = updated.MembershipType;
            existing.IsActive = updated.IsActive;
            existing.ReceiveNotifications = updated.ReceiveNotifications;

            foreach (var tx in Transactions.Where(t => t.MemberId.Equals(existing.MemberId, StringComparison.OrdinalIgnoreCase)))
            {
                tx.MemberName = existing.FullName;
            }

            LogActivity("Member Updated", $"Updated profile for {existing.FullName} ({existing.MemberId})");
            NotifyDataChanged("Members", $"Updated member {existing.MemberId}");
            return (true, $"Member '{existing.FullName}' updated successfully.");
        }

        public static (bool Success, string Message) DeleteMember(string memberId)
        {
            Member? existing = Members.FirstOrDefault(m => m.MemberId.Equals(memberId, StringComparison.OrdinalIgnoreCase));
            if (existing == null)
            {
                return (false, "Member not found.");
            }

            bool hasActiveLoans = Transactions.Any(t => !t.IsReturned && t.MemberId.Equals(memberId, StringComparison.OrdinalIgnoreCase));
            if (hasActiveLoans)
            {
                return (false, "Cannot delete a member who still has unreturned books.");
            }

            Members.Remove(existing);
            LogActivity("Member Deleted", $"Removed member {existing.FullName} ({existing.MemberId})");
            NotifyDataChanged("Members", $"Deleted member {existing.MemberId}");
            return (true, $"Member '{existing.FullName}' deleted.");
        }

        #endregion

        #region Borrowing and Returning

        public static (bool Success, string Message, BorrowTransaction? Transaction) BorrowBook(
            string memberId, string bookId, int durationDays, decimal dailyFineRate = 1.50m)
        {
            if (durationDays <= 0)
            {
                return (false, "Borrowing duration must be at least 1 day.", null);
            }

            Member? member = Members.FirstOrDefault(m => m.MemberId.Equals(memberId, StringComparison.OrdinalIgnoreCase));
            if (member == null)
            {
                return (false, "Please select a valid registered member.", null);
            }
            if (!member.IsActive)
            {
                return (false, $"Member '{member.FullName}' is currently suspended and cannot borrow books.", null);
            }

            Book? book = Books.FirstOrDefault(b => b.BookId.Equals(bookId, StringComparison.OrdinalIgnoreCase));
            if (book == null)
            {
                return (false, "Please select a valid book.", null);
            }
            if (book.AvailableCopies <= 0)
            {
                return (false, $"'{book.Title}' has no available copies left.", null);
            }

            bool alreadyHoldingSameBook = Transactions.Any(t =>
                !t.IsReturned &&
                t.MemberId.Equals(member.MemberId, StringComparison.OrdinalIgnoreCase) &&
                t.BookId.Equals(book.BookId, StringComparison.OrdinalIgnoreCase));

            if (alreadyHoldingSameBook)
            {
                return (false, $"{member.FullName} already has an active loan for '{book.Title}'.", null);
            }

            var tx = new BorrowTransaction
            {
                TransactionId = $"TX-{_nextTransactionNumber++}",
                MemberId = member.MemberId,
                MemberName = member.FullName,
                BookId = book.BookId,
                BookTitle = book.Title,
                BorrowDate = DateTime.Today,
                DurationDays = durationDays,
                DueDate = DateTime.Today.AddDays(durationDays),
                DailyFineRate = dailyFineRate
            };

            book.AvailableCopies -= 1;
            Transactions.Insert(0, tx);

            LogActivity("Borrow", $"{member.FullName} borrowed '{book.Title}' (Due {tx.DueDate:yyyy-MM-dd})");
            NotifyDataChanged("BorrowReturn", $"Borrowed {book.BookId} to {member.MemberId}");
            return (true, $"Transaction {tx.TransactionId} created. Due date: {tx.DueDate:yyyy-MM-dd}.", tx);
        }

        public static (bool Success, string Message) ReturnBook(string transactionId)
        {
            BorrowTransaction? tx = Transactions.FirstOrDefault(t => t.TransactionId.Equals(transactionId, StringComparison.OrdinalIgnoreCase));
            if (tx == null)
            {
                return (false, "Transaction not found.");
            }
            if (tx.IsReturned)
            {
                return (false, "This book has already been returned.");
            }

            tx.ReturnDate = DateTime.Today;
            tx.FinePaid = tx.OverdueDays * tx.DailyFineRate;

            Book? book = Books.FirstOrDefault(b => b.BookId.Equals(tx.BookId, StringComparison.OrdinalIgnoreCase));
            if (book != null && book.AvailableCopies < book.TotalCopies)
            {
                book.AvailableCopies += 1;
            }

            string fineText = tx.FinePaid > 0
                ? $" (Overdue by {tx.OverdueDays} days, Fine: ${tx.FinePaid:0.00})"
                : " (Returned on time)";

            LogActivity("Return", $"{tx.MemberName} returned '{tx.BookTitle}'{fineText}");
            NotifyDataChanged("BorrowReturn", $"Returned {tx.TransactionId}");
            return (true, $"Book '{tx.BookTitle}' returned successfully{fineText}.");
        }

        #endregion

        #region Category Operations

        public static List<string> GetAssignableCategoryNames()
        {
            return Categories
                .Where(c => !string.Equals(c.Id, "CAT-ROOT", StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Name)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(n => n)
                .ToList();
        }

        public static HashSet<string> GetCategorySubtreeNames(string categoryId)
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            CategoryItem? start = Categories.FirstOrDefault(c => c.Id.Equals(categoryId, StringComparison.OrdinalIgnoreCase));
            if (start == null) return result;

            if (start.Id == "CAT-ROOT")
            {
                foreach (var c in Categories.Where(c => c.Id != "CAT-ROOT"))
                {
                    result.Add(c.Name);
                }
                return result;
            }

            var queue = new Queue<CategoryItem>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                CategoryItem current = queue.Dequeue();
                result.Add(current.Name);
                foreach (var child in Categories.Where(c => c.ParentId == current.Id))
                {
                    queue.Enqueue(child);
                }
            }
            return result;
        }

        public static (bool Success, string Message, CategoryItem? Created) AddCategory(string name, string parentId, string iconKey, string description)
        {
            string trimmed = name.Trim();
            if (string.IsNullOrWhiteSpace(trimmed))
            {
                return (false, "Category name cannot be empty.", null);
            }
            if (Categories.Any(c => c.Name.Equals(trimmed, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, $"A category named '{trimmed}' already exists.", null);
            }

            var item = new CategoryItem
            {
                Id = $"CAT-{_nextCategoryNumber++}",
                Name = trimmed,
                ParentId = string.IsNullOrWhiteSpace(parentId) ? "CAT-ROOT" : parentId,
                IconKey = string.IsNullOrWhiteSpace(iconKey) ? "folder" : iconKey,
                Description = description.Trim()
            };

            Categories.Add(item);
            LogActivity("Category Added", $"Created category '{item.Name}'");
            NotifyDataChanged("Categories", $"Added category {item.Name}");
            return (true, $"Category '{item.Name}' created.", item);
        }

        public static (bool Success, string Message) RemoveCategory(string categoryId)
        {
            if (categoryId == "CAT-ROOT")
            {
                return (false, "The root node 'All Categories' cannot be removed.");
            }

            CategoryItem? target = Categories.FirstOrDefault(c => c.Id.Equals(categoryId, StringComparison.OrdinalIgnoreCase));
            if (target == null)
            {
                return (false, "Category not found.");
            }

            if (Categories.Any(c => c.ParentId == target.Id))
            {
                return (false, $"Cannot remove '{target.Name}' because it contains subcategories. Remove child categories first.");
            }

            if (Books.Any(b => b.Category.Equals(target.Name, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, $"Cannot remove '{target.Name}' because books are currently assigned to it.");
            }

            Categories.Remove(target);
            LogActivity("Category Removed", $"Removed category '{target.Name}'");
            NotifyDataChanged("Categories", $"Removed category {target.Name}");
            return (true, $"Category '{target.Name}' removed.");
        }

        #endregion

        #region Fine Math

        /// <summary>
        /// Performs fine calculation with mathematical operations (Section 4 & 10).
        /// </summary>
        public static (decimal TotalFine, decimal DiscountAmount, decimal FinalAmount) CalculateFineBreakdown(
            int overdueDays, decimal finePerDay, decimal discountPercent)
        {
            if (overdueDays < 0) overdueDays = 0;
            if (finePerDay < 0) finePerDay = 0m;
            if (discountPercent < 0) discountPercent = 0m;
            if (discountPercent > 100) discountPercent = 100m;

            decimal totalFine = Math.Round(overdueDays * finePerDay, 2);
            decimal discountAmount = Math.Round(totalFine * (discountPercent / 100m), 2);
            decimal finalAmount = Math.Round(totalFine - discountAmount, 2);
            return (totalFine, discountAmount, finalAmount);
        }

        #endregion
    }
}
