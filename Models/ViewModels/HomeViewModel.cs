namespace LibraryManagementSystem.Models.ViewModels
{
    public class HomeViewModel
    {
        public List<Book> FeaturedBooks { get; set; } = new();
        public List<Book> NewArrivals { get; set; } = new();
        public List<Book> MostBorrowedBooks { get; set; } = new();
        public int TotalBooks { get; set; }
        public int TotalMembers { get; set; }
        public int ActiveBorrows { get; set; }
        public Library? LibraryInfo { get; set; }
        public List<GroupMember> GroupMembers { get; set; } = new();
        public List<AuthorEvent> AuthorEvents { get; set; } = new();
    }

    public class GroupMember
    {
        public string StudentId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
