namespace LibraryManagementSystem.Models
{
    public class AuthorVisitRegistration
    {
        public int Id { get; set; }
        public int EventIndex { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string EventDate { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public DateTime RegisteredAt { get; set; } = DateTime.Now;
    }
}
