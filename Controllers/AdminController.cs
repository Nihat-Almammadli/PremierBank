using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PremierBank.Data;
using PremierBank.Services.Interfaces;
using PremierBank.ViewModels.Admin;
using PremierBank.ViewModels.Support;

namespace PremierBank.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IAuditService _audit;

        public AdminController(AppDbContext db, IAuditService audit)
        {
            _db = db;
            _audit = audit;
        }

        // GET /admin
        public async Task<IActionResult> Index()
        {
            var vm = new AdminDashboardViewModel
            {
                TotalUsers = await _db.Users.CountAsync(u => u.Role == "User"),
                ActiveUsers = await _db.Users.CountAsync(u => u.Role == "User" && u.IsActive),
                FrozenUsers = await _db.Users.CountAsync(u => u.Role == "User" && !u.IsActive),
                PendingLoans = await _db.Loans.CountAsync(l => l.Status == "Pending"),
                OpenTickets = await _db.SupportTickets.CountAsync(t => t.Status == "Open"),
                TotalDeposits = await _db.Transactions.Where(t => t.Type == "Deposit").SumAsync(t => t.Amount),
                RecentLogs = await _db.AuditLogs
                    .Include(l => l.User)
                    .OrderByDescending(l => l.Timestamp)
                    .Take(10)
                    .ToListAsync()
            };
            return View(vm);
        }

        // GET /admin/users
        public async Task<IActionResult> Users()
        {
            var users = await _db.Users
                .Where(u => u.Role == "User")
                .Include(u => u.Accounts)
                .OrderBy(u => u.Username)
                .ToListAsync();
            return View(new AdminUsersViewModel { Users = users });
        }

        // POST /admin/freeze
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Freeze(int userId, bool freeze)
        {
            var target = await _db.Users.FindAsync(userId);
            if (target == null || target.Role == "Admin")
            {
                TempData["Error"] = "User not found or cannot modify admin accounts.";
                return RedirectToAction("Users");
            }

            target.IsActive = !freeze;
            await _db.SaveChangesAsync();

            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var action = freeze ? "frozen" : "unfrozen";
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _audit.LogAsync(adminId, $"Admin {action} account for user '{target.Username}'.", ip);

            TempData["Success"] = $"Account for '{target.Username}' has been {action}.";
            return RedirectToAction("Users");
        }

        // GET /admin/loans
        public async Task<IActionResult> Loans()
        {
            var vm = new AdminLoansViewModel
            {
                PendingLoans = await _db.Loans
                    .Where(l => l.Status == "Pending")
                    .Include(l => l.User)
                    .OrderBy(l => l.RequestDate)
                    .ToListAsync(),
                ReviewedLoans = await _db.Loans
                    .Where(l => l.Status != "Pending")
                    .Include(l => l.User)
                    .OrderByDescending(l => l.ReviewedDate)
                    .Take(20)
                    .ToListAsync()
            };
            return View(vm);
        }

        // POST /admin/reviewloan
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReviewLoan(LoanReviewViewModel model)
        {
            var loan = await _db.Loans.Include(l => l.User).FirstOrDefaultAsync(l => l.LoanId == model.LoanId);
            if (loan == null) return NotFound();

            loan.Status = model.Action == "Approve" ? "Approved" : "Rejected";
            loan.AdminNote = model.AdminNote;
            loan.ReviewedDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var adminId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _audit.LogAsync(adminId,
                $"Loan #{loan.LoanId} for '{loan.User.Username}' was {loan.Status.ToLower()} by admin.", ip);

            TempData["Success"] = $"Loan application has been {loan.Status.ToLower()}.";
            return RedirectToAction("Loans");
        }

        // GET /admin/auditlogs
        public async Task<IActionResult> AuditLogs(int page = 1)
        {
            const int pageSize = 25;
            var logs = await _db.AuditLogs
                .Include(l => l.User)
                .OrderByDescending(l => l.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(await _db.AuditLogs.CountAsync() / (double)pageSize);
            return View(logs);
        }

        // GET /admin/tickets
        public async Task<IActionResult> Tickets()
        {
            var tickets = await _db.SupportTickets
                .Include(t => t.User)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
            return View(tickets);
        }

        // POST /admin/replyticket
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyTicket(AdminReplyViewModel model)
        {
            var ticket = await _db.SupportTickets.FindAsync(model.TicketId);
            if (ticket == null) return NotFound();

            ticket.AdminReply = model.AdminReply;
            ticket.Status = model.NewStatus;
            ticket.RepliedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Reply sent successfully.";
            return RedirectToAction("Tickets");
        }
    }
}
