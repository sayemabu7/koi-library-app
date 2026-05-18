namespace LibraryManagementSystem.Models
{
    public class PasswordResetRequest
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime RequestedAt { get; set; } = DateTime.Now;
        public bool IsPasswordReset { get; set; } = false;
        public DateTime? PasswordResetAt { get; set; }
        public bool IsResolved { get; set; } = false;
        public DateTime? ResolvedAt { get; set; }
    }
}
