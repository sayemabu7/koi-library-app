using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class LibraryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LibraryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Library profile
        public async Task<IActionResult> Index()
        {
            var library = await _context.Libraries
                .Include(l => l.BorrowingConfig)
                .Include(l => l.Books)
                .FirstOrDefaultAsync();

            if (library == null)
                return RedirectToAction("Create");

            return View(library);
        }

        // GET: Library/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Library/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Location,OperatingHours,ContactEmail,ContactPhone,Description,LogoUrl,EstablishedYear,Website")] Library library)
        {
            if (ModelState.IsValid)
            {
                _context.Add(library);
                await _context.SaveChangesAsync();

                // Create default borrowing config
                _context.BorrowingConfigs.Add(new BorrowingConfig { LibraryId = library.Id });
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Library profile has been created successfully.";
                return RedirectToAction("Index");
            }
            return View(library);
        }

        // GET: Library/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var library = await _context.Libraries.FindAsync(id);
            if (library == null) return NotFound();
            return View(library);
        }

        // POST: Library/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Location,OperatingHours,ContactEmail,ContactPhone,Description,LogoUrl,EstablishedYear,Website")] Library library)
        {
            if (id != library.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(library);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Library profile updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Libraries.Any(e => e.Id == library.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction("Index");
            }
            return View(library);
        }

        // GET: Library/EditConfig
        public async Task<IActionResult> EditConfig()
        {
            var library = await _context.Libraries.Include(l => l.BorrowingConfig).FirstOrDefaultAsync();
            if (library?.BorrowingConfig == null)
            {
                TempData["ErrorMessage"] = "No borrowing configuration found.";
                return RedirectToAction("Index");
            }
            return View(library.BorrowingConfig);
        }

        // POST: Library/EditConfig
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditConfig([Bind("Id,LibraryId,LoanDurationDays,RenewalLimit,OverduePenaltyPerDay,MaxBorrowableItems,ReservationHoldDays")] BorrowingConfig config)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(config);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Borrowing configuration updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.BorrowingConfigs.Any(e => e.Id == config.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction("Index");
            }
            return View(config);
        }
    }
}
