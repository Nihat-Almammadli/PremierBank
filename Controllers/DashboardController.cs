using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PremierBank.Data;
using PremierBank.Services;
using PremierBank.ViewModels.Dashboard;

namespace PremierBank.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _db;
        private readonly AccountService _accountService;
        private readonly TransactionService _txService;

        public DashboardController(AppDbContext db, AccountService accountService, TransactionService txService)
        {
            _db = db;
            _accountService = accountService;
            _txService = txService;
        }

        // GET /dashboard
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var accounts = await _accountService.GetUserAccountsAsync(userId);
            var recent = await _txService.GetJournalAsync(userId, page: 1, pageSize: 5);

            var vm = new DashboardViewModel
            {
                Username = User.Identity!.Name!,
                Accounts = accounts,
                RecentTransactions = recent,
                BalanceAzn = accounts.Where(a => a.CurrencyType == "AZN").Sum(a => a.Balance),
                BalanceUsd = accounts.Where(a => a.CurrencyType == "USD").Sum(a => a.Balance),
                BalanceEur = accounts.Where(a => a.CurrencyType == "EUR").Sum(a => a.Balance),
            };

            // Approximate total in AZN (display only)
            vm.TotalBalanceAzn = vm.BalanceAzn + (vm.BalanceUsd * 1.70m) + (vm.BalanceEur * 1.85m);

            return View(vm);
        }

        // GET /dashboard/chart-data — JSON endpoint for Chart.js
        [HttpGet("dashboard/chart-data")]
        public async Task<IActionResult> ChartData()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var accounts = await _accountService.GetUserAccountsAsync(userId);

            var data = new
            {
                labels = new[] { "AZN", "USD", "EUR" },
                values = new[]
                {
                    accounts.Where(a => a.CurrencyType == "AZN").Sum(a => (double)a.Balance),
                    accounts.Where(a => a.CurrencyType == "USD").Sum(a => (double)a.Balance),
                    accounts.Where(a => a.CurrencyType == "EUR").Sum(a => (double)a.Balance)
                }
            };

            return Json(data);
        }
    }
}
