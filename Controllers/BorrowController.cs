using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Authorize]
    public class BorrowController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BorrowController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: Borrow - All transactions (Admin) or member's own (Member)
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            IQueryable<BorrowTransaction> query = _context.BorrowTransactions
                .Include(t => t.Book)
                .Include(t => t.Member);

            if (!User.IsInRole("Admin") && !User.IsInRole("Moderator"))
                query = query.Where(t => t.MemberId == user.Id);

            var transactions = await query
                .OrderByDescending(t => t.BorrowDate)
                .ToListAsync();

            // Auto-update overdue status
            foreach (var t in transactions.Where(t => t.Status == TransactionStatus.Borrowed && t.DueDate < DateTime.Today))
            {
                t.Status = TransactionStatus.Overdue;
            }
            await _context.SaveChangesAsync();

            return View(transactions);
        }

        // GET: Borrow/BorrowBook/5
        public async Task<IActionResult> BorrowBook(int? id)
        {
            if (id == null) return NotFound();
            var book = await _context.Books.Include(b => b.Library).FirstOrDefaultAsync(b => b.Id == id);
            if (book == null) return NotFound();
            if (book.AvailableCopies < 1)
            {
                TempData["ErrorMessage"] = "This book is currently not available. You can reserve it instead.";
                return RedirectToAction("Details", "Books", new { id });
            }

            var user = await _userManager.GetUserAsync(User);
            var config = await _context.BorrowingConfigs.FirstOrDefaultAsync();

            // Check member limits
            var activeBorrows = await _context.BorrowTransactions
                .CountAsync(t => t.MemberId == user!.Id &&
                    (t.Status == TransactionStatus.Borrowed || t.Status == TransactionStatus.Reserved));

            var maxItems = config?.MaxBorrowableItems ?? 5;
            if (activeBorrows >= maxItems)
            {
                TempData["ErrorMessage"] = $"You have reached the maximum limit of {maxItems} borrowed items.";
                return RedirectToAction("Details", "Books", new { id });
            }

            ViewBag.Config = config;
            return View(book);
        }

        // POST: Borrow/BorrowBook
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BorrowBook(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null || book.AvailableCopies < 1)
            {
                TempData["ErrorMessage"] = "This book is not available.";
                return RedirectToAction("Index", "Books");
            }

            var user = await _userManager.GetUserAsync(User);
            var config = await _context.BorrowingConfigs.FirstOrDefaultAsync();
            int loanDays = config?.LoanDurationDays ?? 14;

            var transaction = new BorrowTransaction
            {
                BookId = bookId,
                MemberId = user!.Id,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(loanDays),
                Status = TransactionStatus.Borrowed
            };

            book.AvailableCopies--;
            _context.BorrowTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{book.Title}' has been borrowed. Due date: {transaction.DueDate:dd MMM yyyy}.";
            return RedirectToAction("History");
        }

        // POST: Reserve a book
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReserveBook(int bookId)
        {
            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
            {
                TempData["ErrorMessage"] = "Book not found.";
                return RedirectToAction("Index", "Books");
            }

            var user = await _userManager.GetUserAsync(User);
            var config = await _context.BorrowingConfigs.FirstOrDefaultAsync();
            int holdDays = config?.ReservationHoldDays ?? 3;

            var transaction = new BorrowTransaction
            {
                BookId = bookId,
                MemberId = user!.Id,
                BorrowDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(holdDays),
                Status = TransactionStatus.Reserved
            };

            _context.BorrowTransactions.Add(transaction);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"'{book.Title}' has been reserved. Hold expires: {transaction.DueDate:dd MMM yyyy}.";
            return RedirectToAction("History");
        }

        // GET: Return book
        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Return(int? id)
        {
            if (id == null) return NotFound();
            var transaction = await _context.BorrowTransactions
                .Include(t => t.Book)
                .Include(t => t.Member)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (transaction == null) return NotFound();

            var config = await _context.BorrowingConfigs.FirstOrDefaultAsync();
            if (transaction.Status == TransactionStatus.Overdue || DateTime.Today > transaction.DueDate)
            {
                int daysOverdue = (DateTime.Today - transaction.DueDate).Days;
                transaction.FineAmount = daysOverdue * (config?.OverduePenaltyPerDay ?? 0.50m);
            }
            ViewBag.Config = config;
            return View(transaction);
        }

        // POST: Return book
        [HttpPost]
        [Authorize(Roles = "Admin,Moderator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReturnConfirmed(int id, bool finePaid)
        {
            var transaction = await _context.BorrowTransactions
                .Include(t => t.Book)
                .FirstOrDefaultAsync(t => t.Id == id);
            if (transaction == null) return NotFound();

            var config = await _context.BorrowingConfigs.FirstOrDefaultAsync();
            transaction.ReturnDate = DateTime.Now;
            transaction.Status = TransactionStatus.Returned;
            transaction.FinePaid = finePaid;

            if (DateTime.Today > transaction.DueDate)
            {
                int daysOverdue = (DateTime.Today - transaction.DueDate).Days;
                transaction.FineAmount = daysOverdue * (config?.OverduePenaltyPerDay ?? 0.50m);
            }

            if (transaction.Book != null)
                transaction.Book.AvailableCopies++;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Book returned successfully. Fine: ${transaction.FineAmount:F2}";
            return RedirectToAction("Index");
        }

        // POST: Renew a borrow
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Renew(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            var transaction = await _context.BorrowTransactions
                .Include(t => t.Book)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (transaction == null) return NotFound();
            if (!User.IsInRole("Admin") && !User.IsInRole("Moderator") && transaction.MemberId != user?.Id) return Forbid();

            var config = await _context.BorrowingConfigs.FirstOrDefaultAsync();
            int maxRenewals = config?.RenewalLimit ?? 2;

            if (transaction.RenewalCount >= maxRenewals)
            {
                TempData["ErrorMessage"] = $"Maximum renewals ({maxRenewals}) reached for this book.";
                return RedirectToAction("History");
            }

            if (transaction.Status == TransactionStatus.Overdue)
            {
                TempData["ErrorMessage"] = "Overdue books cannot be renewed. Please return the book first.";
                return RedirectToAction("History");
            }

            transaction.DueDate = transaction.DueDate.AddDays(config?.LoanDurationDays ?? 14);
            transaction.RenewalCount++;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{transaction.Book?.Title}' renewed. New due date: {transaction.DueDate:dd MMM yyyy}.";
            return RedirectToAction("History");
        }

        // GET: Borrow history for current user
        public async Task<IActionResult> History()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            IQueryable<BorrowTransaction> query = _context.BorrowTransactions
                .Include(t => t.Book)
                .Include(t => t.Member);

            if (!User.IsInRole("Admin") && !User.IsInRole("Moderator"))
                query = query.Where(t => t.MemberId == user.Id);

            var transactions = await query.OrderByDescending(t => t.BorrowDate).ToListAsync();
            return View(transactions);
        }
    }
}
