using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PremierBank.Data;
using PremierBank.Models;
using PremierBank.ViewModels.Support;

namespace PremierBank.Controllers
{
    [Authorize]
    public class SupportController : Controller
    {
        private readonly AppDbContext _db;

        public SupportController(AppDbContext db)
        {
            _db = db;
        }

        // GET /support
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var tickets = await _db.SupportTickets
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();

            return View(new SupportIndexViewModel
            {
                Tickets = tickets,
                NewTicket = new CreateTicketViewModel()
            });
        }

        // POST /support/create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind(Prefix = "NewTicket")] CreateTicketViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required fields.";
                return RedirectToAction("Index");
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            _db.SupportTickets.Add(new SupportTicket
            {
                UserId = userId,
                Subject = model.Subject,
                Message = model.Message,
                Status = "Open"
            });

            await _db.SaveChangesAsync();
            TempData["Success"] = "Your message has been sent securely. We will respond shortly.";
            return RedirectToAction("Index");
        }
    }
}
