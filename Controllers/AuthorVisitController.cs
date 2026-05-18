using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Controllers
{
    public class AuthorVisitController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AuthorVisitController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Register(int eventId = 0)
        {
            var events = await _context.AuthorEvents.OrderBy(e => e.CreatedAt).ToListAsync();
            if (!events.Any()) return RedirectToAction("Index", "Home");

            var selected = events.FirstOrDefault(e => e.Id == eventId) ?? events.First();
            ViewBag.SelectedEvent = selected;
            ViewBag.AllEvents = events;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int eventId, string fullName, string email, string? phone)
        {
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email))
            {
                TempData["ErrorMessage"] = "Please provide your full name and email address.";
                return RedirectToAction("Register", new { eventId });
            }

            var ev = await _context.AuthorEvents.FindAsync(eventId);
            if (ev == null) return RedirectToAction("Index", "Home");

            _context.AuthorVisitRegistrations.Add(new AuthorVisitRegistration
            {
                EventIndex = ev.Id,
                EventTitle = ev.Title,
                EventDate = ev.EventDate,
                FullName = fullName.Trim(),
                Email = email.Trim().ToLower(),
                Phone = phone?.Trim(),
                RegisteredAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"You're registered for \"{ev.Title}\" on {ev.EventDate}! We'll send a reminder to {email}.";
            return RedirectToAction("Index", "Home");
        }

        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Registrations()
        {
            var regs = await _context.AuthorVisitRegistrations
                .OrderBy(r => r.EventIndex)
                .ThenByDescending(r => r.RegisteredAt)
                .ToListAsync();
            return View(regs);
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpGet]
        public async Task<IActionResult> ManageEvents()
        {
            var events = await _context.AuthorEvents.OrderBy(e => e.CreatedAt).ToListAsync();
            return View(events);
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEvent(string title, string eventDate, string tag, string tagIcon, string description, string location, string time)
        {
            if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(eventDate))
            {
                TempData["ErrorMessage"] = "Title and date are required.";
                return RedirectToAction("ManageEvents");
            }

            _context.AuthorEvents.Add(new AuthorEvent
            {
                Title = title.Trim(),
                EventDate = eventDate.Trim(),
                Tag = tag?.Trim() ?? "General",
                TagIcon = string.IsNullOrWhiteSpace(tagIcon) ? "fa-microphone-alt" : tagIcon.Trim(),
                Description = description?.Trim() ?? string.Empty,
                Location = location?.Trim() ?? string.Empty,
                Time = time?.Trim() ?? string.Empty,
                CreatedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Event \"{title}\" added successfully.";
            return RedirectToAction("ManageEvents");
        }

        [Authorize(Roles = "Admin,Moderator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEvent(int id)
        {
            var ev = await _context.AuthorEvents.FindAsync(id);
            if (ev != null)
            {
                _context.AuthorEvents.Remove(ev);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Event \"{ev.Title}\" removed.";
            }
            return RedirectToAction("ManageEvents");
        }
    }
}
