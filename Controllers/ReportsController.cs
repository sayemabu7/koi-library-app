using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ReportsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var now = DateTime.Now;
            var members = await _userManager.GetUsersInRoleAsync("Member");

            // Load all transactions into memory to avoid EF Core GroupBy translation issues
            var allTransactions = await _context.BorrowTransactions
                .Include(t => t.Book)
                .Include(t => t.Member)
                .ToListAsync();

            var mostBorrowed = allTransactions
                .Where(t => t.Book != null)
                .GroupBy(t => new { t.BookId, t.Book!.Title, t.Book.Author })
                .Select(g => new BookBorrowStat
                {
                    Title = g.Key.Title,
                    Author = g.Key.Author,
                    BorrowCount = g.Count()
                })
                .OrderByDescending(s => s.BorrowCount)
                .Take(10)
                .ToList();

            var mostActive = allTransactions
                .Where(t => t.Member != null)
                .GroupBy(t => new { t.MemberId, t.Member!.FirstName, t.Member.LastName, t.Member.Email })
                .Select(g => new MemberActivityStat
                {
                    MemberName = g.Key.FirstName + " " + g.Key.LastName,
                    Email = g.Key.Email ?? "",
                    BorrowCount = g.Count()
                })
                .OrderByDescending(s => s.BorrowCount)
                .Take(10)
                .ToList();

            var overdue = allTransactions
                .Where(t => t.Status == TransactionStatus.Overdue ||
                    (t.Status == TransactionStatus.Borrowed && t.DueDate < DateTime.Today))
                .OrderBy(t => t.DueDate)
                .ToList();

            var genreStats = allTransactions
                .Where(t => t.Book != null)
                .GroupBy(t => t.Book!.Genre)
                .Select(g => new GenreStat
                {
                    Genre = g.Key.ToString(),
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count)
                .ToList();

            var monthlyTrends = allTransactions
                .Where(t => t.BorrowDate >= now.AddMonths(-6))
                .GroupBy(t => new { t.BorrowDate.Year, t.BorrowDate.Month })
                .Select(g => new MonthlyBorrowStat
                {
                    Month = g.Key.Year + "-" + g.Key.Month.ToString("D2"),
                    Count = g.Count()
                })
                .OrderBy(s => s.Month)
                .ToList();

            var totalFinesCollected = allTransactions
                .Where(t => t.FinePaid)
                .Sum(t => t.FineAmount);

            var pendingFines = allTransactions
                .Where(t => !t.FinePaid && t.FineAmount > 0)
                .Sum(t => t.FineAmount);

            var viewModel = new ReportViewModel
            {
                TotalBooks = await _context.Books.CountAsync(),
                TotalMembers = members.Count,
                TotalBorrows = allTransactions.Count,
                ActiveBorrows = allTransactions.Count(t => t.Status == TransactionStatus.Borrowed),
                OverdueCount = overdue.Count,
                ReturnedThisMonth = allTransactions.Count(t => t.Status == TransactionStatus.Returned &&
                        t.ReturnDate.HasValue &&
                        t.ReturnDate.Value.Month == now.Month &&
                        t.ReturnDate.Value.Year == now.Year),
                TotalFinesCollected = totalFinesCollected,
                PendingFines = pendingFines,
                MostBorrowedBooks = mostBorrowed,
                MostActiveMembers = mostActive,
                OverdueTransactions = overdue,
                GenreDistribution = genreStats,
                MonthlyTrends = monthlyTrends
            };

            return View(viewModel);
        }
    }
}
