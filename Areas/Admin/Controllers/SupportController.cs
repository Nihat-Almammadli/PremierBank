using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PremierBank.Data;
using PremierBank.ViewModels;

namespace PremierBank.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class SupportController : Controller
    {
        private readonly AppDbContext _db;

        public SupportController(AppDbContext db) => _db = db;

        // GET /Admin/Support (admin landing - redirect to latest ticket details or show message)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var ticket = await _db.SupportTickets
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync();

            if (ticket == null)
                return Content("No support tickets found.");

            return RedirectToAction("Details", new { id = ticket.SupportTicketId });
        }

        // GET /Admin/Support/Details/{id}
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var ticket = await _db.SupportTickets.FindAsync(id);
            if (ticket == null) return NotFound();

            var vm = new AdminReplyViewModel
            {
                TicketId = ticket.SupportTicketId,
                AdminReply = ticket.AdminReply ?? string.Empty,
                NewStatus = ticket.Status ?? "InProgress"
            };

            return View(vm); // renders Areas/Admin/Views/Support/Details.cshtml
        }

        // Legacy GET to /Admin/ReplyTicket -> avoid 404 for old links
        [HttpGet]
        [Route("Admin/ReplyTicket")]
        public IActionResult ReplyTicketLegacy()
        {
            return RedirectToAction("Index");
        }

        // POST /Admin/Support/ReplyTicket
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyTicket(AdminReplyViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required fields.";
                return RedirectToAction("Details", new { id = model.TicketId });
            }

            var ticket = await _db.SupportTickets.FindAsync(model.TicketId);
            if (ticket == null) return NotFound();

            ticket.AdminReply = model.AdminReply;
            ticket.Status = model.NewStatus;
            ticket.RepliedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync();
            TempData["Success"] = "Reply posted.";

            return RedirectToAction("Details", new { id = ticket.SupportTicketId });
        }
    }
}