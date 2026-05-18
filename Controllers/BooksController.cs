using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Books - Browse all books (public)
        public async Task<IActionResult> Index(string? search, string? genre, string? availability, string? sort)
        {
            var query = _context.Books
                .Include(b => b.Library)
                .Include(b => b.BookReviews)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(b => b.Title.Contains(search) || b.Author.Contains(search) || b.ISBN.Contains(search));

            if (!string.IsNullOrEmpty(genre) && Enum.TryParse<BookGenre>(genre, out var genreEnum))
                query = query.Where(b => b.Genre == genreEnum);

            if (availability == "available")
                query = query.Where(b => b.AvailableCopies > 0);
            else if (availability == "unavailable")
                query = query.Where(b => b.AvailableCopies == 0);

            query = sort switch
            {
                "title_asc" => query.OrderBy(b => b.Title),
                "title_desc" => query.OrderByDescending(b => b.Title),
                "author" => query.OrderBy(b => b.Author),
                "newest" => query.OrderByDescending(b => b.DateAdded),
                _ => query.OrderByDescending(b => b.DateAdded)
            };

            ViewBag.Search = search;
            ViewBag.Genre = genre;
            ViewBag.Availability = availability;
            ViewBag.Sort = sort;
            ViewBag.Genres = Enum.GetValues<BookGenre>();

            return View(await query.ToListAsync());
        }

        // GET: Books/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var book = await _context.Books
                .Include(b => b.Library)
                .Include(b => b.BookReviews)
                    .ThenInclude(r => r.Member)
                .Include(b => b.BorrowTransactions)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return NotFound();
            return View(book);
        }

        // GET: Books/Create (Admin only)
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Libraries = await _context.Libraries.ToListAsync();
            ViewBag.Genres = Enum.GetValues<BookGenre>();
            return View();
        }

        // POST: Books/Create
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Title,Author,ISBN,Genre,Summary,PublishedYear,Publisher,CoverImageUrl,TotalCopies,LibraryId,IsFeatured")] Book book)
        {
            if (ModelState.IsValid)
            {
                book.AvailableCopies = book.TotalCopies;
                book.DateAdded = DateTime.Now;
                _context.Add(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Book '{book.Title}' has been added successfully.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Libraries = await _context.Libraries.ToListAsync();
            ViewBag.Genres = Enum.GetValues<BookGenre>();
            return View(book);
        }

        // GET: Books/Edit/5
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            ViewBag.Libraries = await _context.Libraries.ToListAsync();
            ViewBag.Genres = Enum.GetValues<BookGenre>();
            return View(book);
        }

        // POST: Books/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Author,ISBN,Genre,Summary,PublishedYear,Publisher,CoverImageUrl,TotalCopies,AvailableCopies,LibraryId,IsFeatured,DateAdded")] Book book)
        {
            if (id != book.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Book '{book.Title}' has been updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.Id == book.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Libraries = await _context.Libraries.ToListAsync();
            ViewBag.Genres = Enum.GetValues<BookGenre>();
            return View(book);
        }

        // GET: Books/Delete/5
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books.Include(b => b.Library).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: Books/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Book '{book.Title}' has been removed from the collection.";
            }
            return RedirectToAction(nameof(Index));
        }

        // Custom action: Toggle featured status (HD requirement)
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleFeatured(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();
            book.IsFeatured = !book.IsFeatured;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"'{book.Title}' is now {(book.IsFeatured ? "featured" : "not featured")}.";
            return RedirectToAction(nameof(Index));
        }
    }
}
