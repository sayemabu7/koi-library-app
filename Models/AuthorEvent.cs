namespace LibraryManagementSystem.Models
{
    public class AuthorEvent
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string EventDate { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string TagIcon { get; set; } = "fa-microphone-alt";
        public string Description { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
