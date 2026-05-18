using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            context.Database.EnsureCreated();

            // Create any tables/columns that were added after the DB was first created
            // (EnsureCreated does not alter existing databases)
            context.Database.ExecuteSqlRaw(@"
                CREATE TABLE IF NOT EXISTS ""AuthorEvents"" (
                    ""Id"" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT,
                    ""Title"" TEXT NOT NULL DEFAULT '',
                    ""EventDate"" TEXT NOT NULL DEFAULT '',
                    ""Tag"" TEXT NOT NULL DEFAULT '',
                    ""TagIcon"" TEXT NOT NULL DEFAULT 'fa-microphone-alt',
                    ""Description"" TEXT NOT NULL DEFAULT '',
                    ""Location"" TEXT NOT NULL DEFAULT '',
                    ""Time"" TEXT NOT NULL DEFAULT '',
                    ""CreatedAt"" TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
                )");

            try { context.Database.ExecuteSqlRaw(@"ALTER TABLE ""PasswordResetRequests"" ADD COLUMN ""IsPasswordReset"" INTEGER NOT NULL DEFAULT 0"); } catch { }
            try { context.Database.ExecuteSqlRaw(@"ALTER TABLE ""PasswordResetRequests"" ADD COLUMN ""PasswordResetAt"" TEXT NULL"); } catch { }

            // Seed roles
            string[] roles = { "Admin", "Member", "Moderator" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // Seed admin user
            if (await userManager.FindByEmailAsync("admin@library.com") == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@library.com",
                    Email = "admin@library.com",
                    FirstName = "Library",
                    LastName = "Administrator",
                    EmailConfirmed = true,
                    IsActive = true,
                    MembershipDate = DateTime.Now
                };
                var result = await userManager.CreateAsync(admin, "Admin@123456");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            // Seed member user
            if (await userManager.FindByEmailAsync("member@library.com") == null)
            {
                var member = new ApplicationUser
                {
                    UserName = "member@library.com",
                    Email = "member@library.com",
                    FirstName = "John",
                    LastName = "Reader",
                    EmailConfirmed = true,
                    IsActive = true,
                    MembershipDate = DateTime.Now
                };
                var result = await userManager.CreateAsync(member, "Member@123456");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(member, "Member");
            }

            // Seed library
            if (!context.Libraries.Any())
            {
                var library = new Library
                {
                    Name = "KOI City Library",
                    Location = "11 York St, Sydney New South Wales 2000",
                    OperatingHours = "Monday–Friday: 8:00 AM – 8:00 PM | Saturday: 9:00 AM – 5:00 PM | Sunday: Closed",
                    ContactEmail = "info@koilibrary.edu.au",
                    ContactPhone = "+61 3 9999 0000",
                    Description = "KOI City Library is a modern digital-friendly library serving students, researchers and the community with an extensive collection of books, journals, and digital resources.",
                    EstablishedYear = 2010,
                    Website = "https://www.koilibrary.edu.au"
                };
                context.Libraries.Add(library);
                await context.SaveChangesAsync();

                // Seed borrowing config
                context.BorrowingConfigs.Add(new BorrowingConfig
                {
                    LibraryId = library.Id,
                    LoanDurationDays = 14,
                    RenewalLimit = 2,
                    OverduePenaltyPerDay = 0.50m,
                    MaxBorrowableItems = 5,
                    ReservationHoldDays = 3
                });
                await context.SaveChangesAsync();

                // Seed books
                var books = new List<Book>
                {
                    new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", Genre = BookGenre.Technology,
                        Summary = "A handbook of agile software craftsmanship that teaches the principles, patterns and practices of writing clean code.", PublishedYear = 2008,
                        Publisher = "Prentice Hall", TotalCopies = 4, AvailableCopies = 4, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/41xShlnTZTL._SX376_BO1,204,203,200_.jpg" },
                    new Book { Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565", Genre = BookGenre.Fiction,
                        Summary = "A story of the mysteriously wealthy Jay Gatsby and his love for the beautiful Daisy Buchanan, set in the Jazz Age.", PublishedYear = 1925,
                        Publisher = "Scribner", TotalCopies = 5, AvailableCopies = 5, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/71FTb9X6wsL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "A Brief History of Time", Author = "Stephen Hawking", ISBN = "9780553380163", Genre = BookGenre.Science,
                        Summary = "A landmark volume in science writing by one of the great minds of our time, Stephen Hawking's book explains complex cosmology simply.", PublishedYear = 1988,
                        Publisher = "Bantam Books", TotalCopies = 3, AvailableCopies = 3, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/A1xkFZX5k-L._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "9780061935466", Genre = BookGenre.Fiction,
                        Summary = "A timeless story of racial injustice and the loss of innocence, told through the eyes of Scout Finch in the American South.", PublishedYear = 1960,
                        Publisher = "HarperCollins", TotalCopies = 4, AvailableCopies = 4, LibraryId = library.Id, IsFeatured = false,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/71FxgtFKcQL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "Design Patterns", Author = "Gang of Four", ISBN = "9780201633610", Genre = BookGenre.Technology,
                        Summary = "Capturing a wealth of experience about the design of object-oriented software, this book presents 23 patterns and is widely regarded as a foundational reference.", PublishedYear = 1994,
                        Publisher = "Addison-Wesley", TotalCopies = 2, AvailableCopies = 2, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/51szD9HC9pL._SX395_BO1,204,203,200_.jpg" },
                    new Book { Title = "Sapiens: A Brief History of Humankind", Author = "Yuval Noah Harari", ISBN = "9780062316097", Genre = BookGenre.History,
                        Summary = "A sweeping narrative of humanity's creation and evolution that explores how Homo sapiens came to dominate the world.", PublishedYear = 2011,
                        Publisher = "Harper", TotalCopies = 3, AvailableCopies = 3, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/713jIoMO3UL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "1984", Author = "George Orwell", ISBN = "9780451524935", Genre = BookGenre.Fiction,
                        Summary = "A dystopian novel set in a totalitarian society, exploring themes of government surveillance, propaganda and the suppression of free thought.", PublishedYear = 1949,
                        Publisher = "Signet Classic", TotalCopies = 5, AvailableCopies = 5, LibraryId = library.Id, IsFeatured = false,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/71kxa1-0mfL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "The Pragmatic Programmer", Author = "David Thomas & Andrew Hunt", ISBN = "9780135957059", Genre = BookGenre.Technology,
                        Summary = "Your journey to mastery as a developer — packed with tips, tricks and practical guidance for writing better software.", PublishedYear = 2019,
                        Publisher = "Addison-Wesley", TotalCopies = 3, AvailableCopies = 3, LibraryId = library.Id, IsFeatured = false,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/71f743sOPoL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "Pride and Prejudice", Author = "Jane Austen", ISBN = "9780141439518", Genre = BookGenre.Fiction,
                        Summary = "A romantic novel following Elizabeth Bennet as she navigates manners, morality, and marriage in early 19th-century England.", PublishedYear = 1813,
                        Publisher = "Penguin Classics", TotalCopies = 4, AvailableCopies = 4, LibraryId = library.Id, IsFeatured = false,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/71Q1tPupKjL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "The Alchemist", Author = "Paulo Coelho", ISBN = "9780062315007", Genre = BookGenre.Fiction,
                        Summary = "A magical story of Santiago, an Andalusian shepherd boy who yearns to travel in search of a treasure as extraordinary as any ever found.", PublishedYear = 1988,
                        Publisher = "HarperOne", TotalCopies = 5, AvailableCopies = 5, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/71aFt4+OTOL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "Atomic Habits", Author = "James Clear", ISBN = "9780735211292", Genre = BookGenre.NonFiction,
                        Summary = "An easy and proven way to build good habits and break bad ones through tiny changes that yield remarkable results.", PublishedYear = 2018,
                        Publisher = "Avery", TotalCopies = 4, AvailableCopies = 4, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/81wgcld4wxL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "Harry Potter and the Philosopher's Stone", Author = "J.K. Rowling", ISBN = "9780439708180", Genre = BookGenre.Fantasy,
                        Summary = "The first adventure in the beloved Harry Potter series follows a young wizard's journey at Hogwarts School of Witchcraft and Wizardry.", PublishedYear = 1997,
                        Publisher = "Scholastic", TotalCopies = 6, AvailableCopies = 6, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "https://m.media-amazon.com/images/I/81YOuOGFCJL._AC_UF1000,1000_QL80_.jpg" },
                    new Book { Title = "Artificial Intelligence: A Modern Approach", Author = "Stuart Russell & Peter Norvig", ISBN = "9780136042594", Genre = BookGenre.Technology,
                        Summary = "The leading textbook in artificial intelligence, used in over 1,400 universities worldwide. Covers intelligent agents, search, reasoning, machine learning and deep learning with rigorous and practical depth.",
                        PublishedYear = 2020, Publisher = "Pearson", TotalCopies = 3, AvailableCopies = 3, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "/images/ai-modern-approach.png" },
                    new Book { Title = "Programming C# 12", Author = "Ian Griffiths", ISBN = "9781098158972", Genre = BookGenre.Technology,
                        Summary = "Master the latest features of C# 12 with this comprehensive guide. Covers nullable reference types, pattern matching, records, async streams, and modern .NET development practices.",
                        PublishedYear = 2023, Publisher = "O'Reilly Media", TotalCopies = 4, AvailableCopies = 4, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "/images/programming-csharp-12.png" },
                    new Book { Title = "Programming C# 10", Author = "Ian Griffiths", ISBN = "9781098117818", Genre = BookGenre.Technology,
                        Summary = "A thorough guide to C# 10 and .NET 6, covering generics, LINQ, async/await, and the full object-oriented and functional programming capabilities of modern C#.",
                        PublishedYear = 2022, Publisher = "O'Reilly Media", TotalCopies = 3, AvailableCopies = 3, LibraryId = library.Id, IsFeatured = false,
                        CoverImageUrl = "/images/programming-csharp-10.png" },
                    new Book { Title = "Modern Web Development with ASP.NET Core", Author = "Dino Esposito", ISBN = "9781509302628", Genre = BookGenre.Technology,
                        Summary = "An in-depth guide to building modern, scalable web applications with ASP.NET Core MVC, Razor Pages, Web API, Entity Framework Core, and deployment strategies for real-world projects.",
                        PublishedYear = 2021, Publisher = "Microsoft Press", TotalCopies = 3, AvailableCopies = 3, LibraryId = library.Id, IsFeatured = true,
                        CoverImageUrl = "/images/modern-web-aspnet.png" }
                };

                context.Books.AddRange(books);
                await context.SaveChangesAsync();
            }

            // Seed author events
            if (!context.AuthorEvents.Any())
            {
                context.AuthorEvents.AddRange(
                    new AuthorEvent
                    {
                        Title = "Ian Griffiths — Modern C# in Practice",
                        EventDate = "12 Jun 2026",
                        Tag = "Technology",
                        TagIcon = "fa-laptop-code",
                        Description = "The author of <em>Programming C# 12</em> discusses how modern C# features transform everyday development. Q&amp;A session included.",
                        Location = "KOI City Library — Room B2",
                        Time = "2:00 PM – 4:00 PM"
                    },
                    new AuthorEvent
                    {
                        Title = "AI & the Future of Knowledge — Panel Discussion",
                        EventDate = "19 Jun 2026",
                        Tag = "Artificial Intelligence",
                        TagIcon = "fa-robot",
                        Description = "Inspired by <em>AI: A Modern Approach</em>, this panel of researchers explores how AI is reshaping education, research, and libraries.",
                        Location = "KOI City Library — Main Hall",
                        Time = "10:00 AM – 12:00 PM"
                    },
                    new AuthorEvent
                    {
                        Title = "Dino Esposito — Building with ASP.NET Core",
                        EventDate = "26 Jun 2026",
                        Tag = "Web Development",
                        TagIcon = "fa-globe",
                        Description = "Author of <em>Modern Web Development with ASP.NET Core</em> presents real-world patterns for scalable MVC and Razor Pages applications.",
                        Location = "KOI City Library — Room A1",
                        Time = "3:00 PM – 5:00 PM"
                    },
                    new AuthorEvent
                    {
                        Title = "The Art of Clean Code — Robert C. Martin Tribute Talk",
                        EventDate = "3 Jul 2026",
                        Tag = "Software Craft",
                        TagIcon = "fa-broom",
                        Description = "A curated discussion of the principles in <em>Clean Code</em> — how naming, functions, and comments shape software quality. Led by KOI faculty.",
                        Location = "KOI City Library — Room B1",
                        Time = "1:00 PM – 3:00 PM"
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}
