namespace LibraryManagementSystem.Models.ViewModels
{
    public class ReportViewModel
    {
        public int TotalBooks { get; set; }
        public int TotalMembers { get; set; }
        public int TotalBorrows { get; set; }
        public int ActiveBorrows { get; set; }
        public int OverdueCount { get; set; }
        public int ReturnedThisMonth { get; set; }
        public decimal TotalFinesCollected { get; set; }
        public decimal PendingFines { get; set; }

        public List<BookBorrowStat> MostBorrowedBooks { get; set; } = new();
        public List<MemberActivityStat> MostActiveMembers { get; set; } = new();
        public List<BorrowTransaction> OverdueTransactions { get; set; } = new();
        public List<GenreStat> GenreDistribution { get; set; } = new();
        public List<MonthlyBorrowStat> MonthlyTrends { get; set; } = new();
    }

    public class BookBorrowStat
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
    }

    public class MemberActivityStat
    {
        public string MemberName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int BorrowCount { get; set; }
    }

    public class GenreStat
    {
        public string Genre { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class MonthlyBorrowStat
    {
        public string Month { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
