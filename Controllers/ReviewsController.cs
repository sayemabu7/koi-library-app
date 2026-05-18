using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class ReviewsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReviewsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: All reviews for a book
        [AllowAnonymous]
        public async Task<IActionResult> BookReviews(int bookId)
        {
            var book = await _context.Books
                .Include(b => b.BookReviews)
                    .ThenInclude(r => r.Member)
                .FirstOrDefaultAsync(b => b.Id == bookId);

            if (book == null) return NotFound();
            ViewBag.Book = book;
            return View(book.BookReviews.Where(r => r.IsApproved).OrderByDescending(r => r.ReviewDate).ToList());
        }

        // GET: Leave a review
        public async Task<IActionResult> Create(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound();

            var user = await _userManager.GetUserAsync(User);
            var hasBorrowed = await _context.BorrowTransactions
                .AnyAsync(t => t.BookId == bookId && t.MemberId == user!.Id && t.Status == TransactionStatus.Returned);

            if (!hasBorrowed && !User.IsInRole("Admin"))
            {
                TempData["ErrorMessage"] = "You can only review books you have read (returned).";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var existingReview = await _context.BookReviews
                .AnyAsync(r => r.BookId == bookId && r.MemberId == user!.Id);

            if (existingReview)
            {
                TempData["ErrorMessage"] = "You have already submitted a review for this book.";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            ViewBag.Book = book;
            return View(new BookReview { BookId = bookId });
        }

        // POST: Leave a review
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookId,Rating,Comment")] BookReview review)
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.GetUserAsync(User);
                review.MemberId = user!.Id;
                review.ReviewDate = DateTime.Now;
                review.IsApproved = true;
                _context.BookReviews.Add(review);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Your review has been submitted. Thank you for your feedback!";
                return RedirectToAction("Details", "Books", new { id = review.BookId });
            }

            ViewBag.Book = await _context.Books.FindAsync(review.BookId);
            return View(review);
        }

        // Admin: Manage all reviews
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Manage()
        {
            var reviews = await _context.BookReviews
                .Include(r => r.Book)
                .Include(r => r.Member)
                .OrderByDescending(r => r.ReviewDate)
                .ToListAsync();
            return View(reviews);
        }

        // POST: Admin approve/reject review
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleApproval(int id)
        {
            var review = await _context.BookReviews.FindAsync(id);
            if (review == null) return NotFound();
            review.IsApproved = !review.IsApproved;
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Review has been {(review.IsApproved ? "approved" : "hidden")}.";
            return RedirectToAction("Manage");
        }

        // POST: Delete review
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _context.BookReviews.FindAsync(id);
            if (review != null)
            {
                _context.BookReviews.Remove(review);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Review deleted successfully.";
            }
            return RedirectToAction("Manage");
        }
    }
}
