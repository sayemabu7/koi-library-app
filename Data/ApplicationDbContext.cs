using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Library> Libraries { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<BorrowTransaction> BorrowTransactions { get; set; }
        public DbSet<BorrowingConfig> BorrowingConfigs { get; set; }
        public DbSet<BookReview> BookReviews { get; set; }
        public DbSet<PasswordResetRequest> PasswordResetRequests { get; set; }
        public DbSet<AuthorVisitRegistration> AuthorVisitRegistrations { get; set; }
        public DbSet<AuthorEvent> AuthorEvents { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Library -> Books (one-to-many)
            builder.Entity<Book>()
                .HasOne(b => b.Library)
                .WithMany(l => l.Books)
                .HasForeignKey(b => b.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Library -> BorrowingConfig (one-to-one)
            builder.Entity<BorrowingConfig>()
                .HasOne(bc => bc.Library)
                .WithOne(l => l.BorrowingConfig)
                .HasForeignKey<BorrowingConfig>(bc => bc.LibraryId)
                .OnDelete(DeleteBehavior.Cascade);

            // Book -> BorrowTransactions (one-to-many)
            builder.Entity<BorrowTransaction>()
                .HasOne(bt => bt.Book)
                .WithMany(b => b.BorrowTransactions)
                .HasForeignKey(bt => bt.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // ApplicationUser -> BorrowTransactions (one-to-many)
            builder.Entity<BorrowTransaction>()
                .HasOne(bt => bt.Member)
                .WithMany(u => u.BorrowTransactions)
                .HasForeignKey(bt => bt.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Book -> BookReviews (one-to-many)
            builder.Entity<BookReview>()
                .HasOne(br => br.Book)
                .WithMany(b => b.BookReviews)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Cascade);

            // ApplicationUser -> BookReviews (one-to-many)
            builder.Entity<BookReview>()
                .HasOne(br => br.Member)
                .WithMany(u => u.BookReviews)
                .HasForeignKey(br => br.MemberId)
                .OnDelete(DeleteBehavior.Cascade);

            // Unique constraint: one review per member per book
            builder.Entity<BookReview>()
                .HasIndex(br => new { br.BookId, br.MemberId })
                .IsUnique();

            // Configure decimal precision
            builder.Entity<BorrowingConfig>()
                .Property(bc => bc.OverduePenaltyPerDay)
                .HasColumnType("decimal(10,2)");

            builder.Entity<BorrowTransaction>()
                .Property(bt => bt.FineAmount)
                .HasColumnType("decimal(10,2)");
        }
    }
}
