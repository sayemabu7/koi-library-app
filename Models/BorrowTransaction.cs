using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public enum TransactionStatus
    {
        Reserved, Borrowed, Returned, Overdue, Cancelled
    }

    public class BorrowTransaction
    {
        public int Id { get; set; }

        [Required]
        [ForeignKey("Book")]
        public int BookId { get; set; }
        public Book? Book { get; set; }

        [Required]
        public string MemberId { get; set; } = string.Empty;

        [ForeignKey("MemberId")]
        public ApplicationUser? Member { get; set; }

        [Display(Name = "Borrow Date")]
        [DataType(DataType.Date)]
        public DateTime BorrowDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Due date is required.")]
        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Return Date")]
        [DataType(DataType.Date)]
        public DateTime? ReturnDate { get; set; }

        public TransactionStatus Status { get; set; } = TransactionStatus.Borrowed;

        [Display(Name = "Renewal Count")]
        [Range(0, 10, ErrorMessage = "Renewal count must be between 0 and 10.")]
        public int RenewalCount { get; set; } = 0;

        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Fine Amount")]
        [Range(0, 9999.99, ErrorMessage = "Fine amount must be a positive value.")]
        public decimal FineAmount { get; set; } = 0;

        [Display(Name = "Fine Paid")]
        public bool FinePaid { get; set; } = false;

        [StringLength(500)]
        public string? Notes { get; set; }

        [NotMapped]
        public bool IsOverdue => Status == TransactionStatus.Borrowed && DueDate < DateTime.Today;

        [NotMapped]
        public int DaysOverdue => IsOverdue ? (DateTime.Today - DueDate).Days : 0;
    }
}
