using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagementSystem.Models
{
    public enum BookGenre
    {
        Fiction, NonFiction, Science, Technology, History, Biography,
        Mystery, Romance, Fantasy, Horror, Poetry, Children, Other
    }

    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Book title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author name is required.")]
        [StringLength(100, ErrorMessage = "Author name cannot exceed 100 characters.")]
        public string Author { get; set; } = string.Empty;

        [Required(ErrorMessage = "ISBN is required.")]
        [StringLength(20, ErrorMessage = "ISBN cannot exceed 20 characters.")]
        [RegularExpression(@"^(?=(?:\D*\d){10}(?:(?:\D*\d){3})?$)[\d-]+$", ErrorMessage = "Please enter a valid ISBN (10 or 13 digits).")]
        public string ISBN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a genre.")]
        public BookGenre Genre { get; set; }

        [StringLength(2000, ErrorMessage = "Summary cannot exceed 2000 characters.")]
        public string? Summary { get; set; }

        [Display(Name = "Published Year")]
        [Range(1000, 2100, ErrorMessage = "Please enter a valid publication year.")]
        public int? PublishedYear { get; set; }

        [StringLength(100, ErrorMessage = "Publisher name cannot exceed 100 characters.")]
        public string? Publisher { get; set; }

        [Display(Name = "Cover Image URL")]
        public string? CoverImageUrl { get; set; }

        [Required(ErrorMessage = "Total copies is required.")]
        [Range(1, 1000, ErrorMessage = "Total copies must be between 1 and 1000.")]
        [Display(Name = "Total Copies")]
        public int TotalCopies { get; set; } = 1;

        [Display(Name = "Available Copies")]
        public int AvailableCopies { get; set; } = 1;

        [Display(Name = "Date Added")]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [Display(Name = "Is Featured")]
        public bool IsFeatured { get; set; }

        [ForeignKey("Library")]
        public int LibraryId { get; set; }
        public Library? Library { get; set; }

        public ICollection<BorrowTransaction> BorrowTransactions { get; set; } = new List<BorrowTransaction>();
        public ICollection<BookReview> BookReviews { get; set; } = new List<BookReview>();

        [NotMapped]
        public double AverageRating => BookReviews.Any() ? BookReviews.Average(r => r.Rating) : 0;

        [NotMapped]
        public bool IsAvailable => AvailableCopies > 0;
    }
}
