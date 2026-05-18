using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public class BorrowingConfig
    {
        public int Id { get; set; }

        [Required]
        [ForeignKey("Library")]
        public int LibraryId { get; set; }
        public Library? Library { get; set; }

        [Required(ErrorMessage = "Loan duration is required.")]
        [Range(1, 365, ErrorMessage = "Loan duration must be between 1 and 365 days.")]
        [Display(Name = "Loan Duration (Days)")]
        public int LoanDurationDays { get; set; } = 14;

        [Required(ErrorMessage = "Renewal limit is required.")]
        [Range(0, 10, ErrorMessage = "Renewal limit must be between 0 and 10.")]
        [Display(Name = "Max Renewals Allowed")]
        public int RenewalLimit { get; set; } = 2;

        [Required(ErrorMessage = "Overdue penalty is required.")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, 100, ErrorMessage = "Penalty per day must be between $0 and $100.")]
        [Display(Name = "Overdue Penalty Per Day ($)")]
        public decimal OverduePenaltyPerDay { get; set; } = 0.50m;

        [Required(ErrorMessage = "Maximum borrowable items is required.")]
        [Range(1, 50, ErrorMessage = "Maximum borrowable items must be between 1 and 50.")]
        [Display(Name = "Max Borrowable Items")]
        public int MaxBorrowableItems { get; set; } = 5;

        [Display(Name = "Reservation Hold Days")]
        [Range(1, 30, ErrorMessage = "Reservation hold days must be between 1 and 30.")]
        public int ReservationHoldDays { get; set; } = 3;
    }
}
