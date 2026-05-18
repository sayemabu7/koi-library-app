using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Library
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Library name is required.")]
        [StringLength(100, ErrorMessage = "Library name cannot exceed 100 characters.")]
        [Display(Name = "Library Name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Location is required.")]
        [StringLength(200, ErrorMessage = "Location cannot exceed 200 characters.")]
        public string Location { get; set; } = string.Empty;

        [Required(ErrorMessage = "Operating hours are required.")]
        [StringLength(200, ErrorMessage = "Operating hours cannot exceed 200 characters.")]
        [Display(Name = "Operating Hours")]
        public string OperatingHours { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact email is required.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Contact Email")]
        public string ContactEmail { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Please enter a valid phone number.")]
        [Display(Name = "Contact Phone")]
        public string? ContactPhone { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string? Description { get; set; }

        [Display(Name = "Logo URL")]
        public string? LogoUrl { get; set; }

        [Display(Name = "Established Year")]
        [Range(1800, 2100, ErrorMessage = "Please enter a valid year between 1800 and 2100.")]
        public int? EstablishedYear { get; set; }

        [Display(Name = "Website")]
        [Url(ErrorMessage = "Please enter a valid URL.")]
        public string? Website { get; set; }

        public ICollection<Book> Books { get; set; } = new List<Book>();
        public BorrowingConfig? BorrowingConfig { get; set; }
    }
}
