using System.Diagnostics;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var totalMembers = (await _userManager.GetUsersInRoleAsync("Member")).Count;

            var viewModel = new HomeViewModel
            {
                FeaturedBooks = await _context.Books
                    .Include(b => b.BookReviews)
                    .Where(b => b.IsFeatured)
                    .OrderByDescending(b => b.DateAdded)
                    .Take(6)
                    .ToListAsync(),
                NewArrivals = await _context.Books
                    .Include(b => b.BookReviews)
                    .OrderByDescending(b => b.DateAdded)
                    .Take(4)
                    .ToListAsync(),
                MostBorrowedBooks = await _context.Books
                    .Include(b => b.BorrowTransactions)
                    .Include(b => b.BookReviews)
                    .OrderByDescending(b => b.BorrowTransactions.Count)
                    .Take(4)
                    .ToListAsync(),
                TotalBooks = await _context.Books.CountAsync(),
                TotalMembers = totalMembers,
                ActiveBorrows = await _context.BorrowTransactions
                    .CountAsync(t => t.Status == TransactionStatus.Borrowed),
                LibraryInfo = await _context.Libraries.FirstOrDefaultAsync(),
                AuthorEvents = await _context.AuthorEvents.OrderBy(e => e.CreatedAt).ToListAsync(),
                GroupMembers = new List<GroupMember>
                {
                    new GroupMember { StudentId = "KOI-10001", FullName = "Group Member One", Role = "Lead Developer" },
                    new GroupMember { StudentId = "KOI-10002", FullName = "Group Member Two", Role = "Backend Developer" },
                    new GroupMember { StudentId = "KOI-10003", FullName = "Group Member Three", Role = "Frontend Developer" },
                    new GroupMember { StudentId = "KOI-10004", FullName = "Group Member Four", Role = "Database Designer" }
                }
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
