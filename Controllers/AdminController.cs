using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public AdminController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Dashboard with key stats
        public async Task<IActionResult> Dashboard()
        {
            var members = await _userManager.GetUsersInRoleAsync("Member");
            ViewBag.TotalBooks = await _context.Books.CountAsync();
            ViewBag.TotalMembers = members.Count;
            ViewBag.ActiveBorrows = await _context.BorrowTransactions
                .CountAsync(t => t.Status == TransactionStatus.Borrowed);
            ViewBag.OverdueCount = await _context.BorrowTransactions
                .CountAsync(t => t.Status == TransactionStatus.Overdue ||
                    (t.Status == TransactionStatus.Borrowed && t.DueDate < DateTime.Today));
            ViewBag.PendingFines = await _context.BorrowTransactions
                .Where(t => !t.FinePaid && t.FineAmount > 0)
                .SumAsync(t => t.FineAmount);
            ViewBag.RecentTransactions = await _context.BorrowTransactions
                .Include(t => t.Book)
                .Include(t => t.Member)
                .OrderByDescending(t => t.BorrowDate)
                .Take(5)
                .ToListAsync();
            ViewBag.PasswordResetRequests = await _context.PasswordResetRequests
                .Where(r => !r.IsResolved)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();
            ViewBag.AuthorVisitRegistrations = await _context.AuthorVisitRegistrations
                .OrderByDescending(r => r.RegisteredAt)
                .ToListAsync();
            return View();
        }

        // Mark a password reset request as resolved (dismiss without resetting)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResolvePasswordRequest(int id)
        {
            var request = await _context.PasswordResetRequests.FindAsync(id);
            if (request != null)
            {
                request.IsResolved = true;
                request.ResolvedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Dashboard");
        }

        // Show reset password form for a member (from a password reset request)
        [HttpGet]
        public async Task<IActionResult> ResetMemberPassword(int requestId)
        {
            var request = await _context.PasswordResetRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            ViewBag.RequestId = requestId;
            ViewBag.Email = request.Email;
            return View();
        }

        // Actually reset the member's password
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetMemberPassword(int requestId, string newPassword)
        {
            var request = await _context.PasswordResetRequests.FindAsync(requestId);
            if (request == null) return NotFound();

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
            {
                TempData["ErrorMessage"] = "Password must be at least 8 characters with uppercase, lowercase, digit, and special character.";
                ViewBag.RequestId = requestId;
                ViewBag.Email = request.Email;
                return View();
            }

            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                TempData["ErrorMessage"] = $"No account found for {request.Email}.";
                return RedirectToAction("Dashboard");
            }

            // Remove old password then set new one — ensures old password is completely invalidated
            await _userManager.RemovePasswordAsync(user);
            var result = await _userManager.AddPasswordAsync(user, newPassword);

            if (result.Succeeded)
            {
                // Force security stamp update so any existing login sessions are immediately invalidated
                await _userManager.UpdateSecurityStampAsync(user);

                // Mark as password-reset but NOT resolved — stays visible until admin clicks Mark as Resolved
                request.IsPasswordReset = true;
                request.PasswordResetAt = DateTime.Now;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Password for {request.Email} has been reset. Old password is now invalid. Inform the member of their new password, then mark the request as resolved.";
                return RedirectToAction("Dashboard");
            }

            TempData["ErrorMessage"] = "Failed to reset password: " + string.Join(", ", result.Errors.Select(e => e.Description));
            ViewBag.RequestId = requestId;
            ViewBag.Email = request.Email;
            return View();
        }

        // Mark a password reset request as fully resolved (removes from dashboard)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkRequestResolved(int id)
        {
            var request = await _context.PasswordResetRequests.FindAsync(id);
            if (request != null)
            {
                request.IsResolved = true;
                request.ResolvedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Dashboard");
        }

        // Manage members
        public async Task<IActionResult> Members()
        {
            var members = await _userManager.GetUsersInRoleAsync("Member");
            var moderators = await _userManager.GetUsersInRoleAsync("Moderator");
            ViewBag.ModeratorIds = moderators.Select(m => m.Id).ToHashSet();
            return View(members);
        }

        // Toggle member active status
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleMemberStatus(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.IsActive = !user.IsActive;
            await _userManager.UpdateAsync(user);
            TempData["SuccessMessage"] = $"Member {user.FullName} has been {(user.IsActive ? "activated" : "deactivated")}.";
            return RedirectToAction("Members");
        }

        // Assign moderator role to a member
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignModerator(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            if (!await _userManager.IsInRoleAsync(user, "Moderator"))
                await _userManager.AddToRoleAsync(user, "Moderator");
            TempData["SuccessMessage"] = $"{user.FullName} has been assigned as Moderator.";
            return RedirectToAction("Members");
        }

        // Remove moderator role from a member
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveModerator(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();
            if (await _userManager.IsInRoleAsync(user, "Moderator"))
                await _userManager.RemoveFromRoleAsync(user, "Moderator");
            TempData["SuccessMessage"] = $"{user.FullName}'s Moderator access has been removed.";
            return RedirectToAction("Members");
        }
    }
}
