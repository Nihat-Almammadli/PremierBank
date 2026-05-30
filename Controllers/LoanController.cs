using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PremierBank.Data;
using PremierBank.Models;
using PremierBank.Services.Interfaces;
using PremierBank.ViewModels.Loan;

namespace PremierBank.Controllers
{
    [Authorize]
    public class LoanController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IAuditService _audit;

        public LoanController(AppDbContext db, IAuditService audit)
        {
            _db = db;
            _audit = audit;
        }

        // GET /loan
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var loans = await _db.Loans
                .Where(l => l.UserId == userId)
                .OrderByDescending(l => l.RequestDate)
                .ToListAsync();

            var vm = new LoanListViewModel
            {
                ActiveLoans = loans.Where(l => l.Status == "Pending" || l.Status == "Approved").ToList(),
                PastLoans = loans.Where(l => l.Status == "Rejected").ToList()
            };
            return View(vm);
        }

        // GET /loan/apply
        [HttpGet]
        public IActionResult Apply() => View(new LoanApplicationViewModel());

        // POST /loan/apply
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Apply(LoanApplicationViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Prevent multiple pending loans
            if (await _db.Loans.AnyAsync(l => l.UserId == userId && l.Status == "Pending"))
            {
                TempData["Error"] = "You already have a pending loan application.";
                return RedirectToAction("Index");
            }

            var loan = new Loan
            {
                UserId = userId,
                Amount = model.Amount,
                TermMonths = model.TermMonths,
                InterestRate = 12.00m,
                Purpose = model.Purpose,
                Status = "Pending",
                RequestDate = DateTime.UtcNow
            };

            _db.Loans.Add(loan);
            await _db.SaveChangesAsync();

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _audit.LogAsync(userId, $"Loan application submitted for {model.Amount:N2} AZN.", ip);

            TempData["Success"] = "Loan application submitted successfully. You will be notified upon review.";
            return RedirectToAction("Index");
        }
    }
}
