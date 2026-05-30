using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PremierBank.Services;
using PremierBank.Services.Interfaces;
using PremierBank.ViewModels.Transaction;

namespace PremierBank.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly TransactionService _txService;
        private readonly AccountService _accountService;
        private readonly IAuditService _audit;

        public TransactionController(TransactionService txService, AccountService accountService, IAuditService audit)
        {
            _txService = txService;
            _accountService = accountService;
            _audit = audit;
        }

        // GET /transaction/transfer
        [HttpGet]
        public async Task<IActionResult> Transfer()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var vm = new TransferViewModel
            {
                UserAccounts = await _accountService.GetUserAccountsAsync(userId)
            };
            return View(vm);
        }

        // POST /transaction/transfer
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Transfer(TransferViewModel model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (!ModelState.IsValid)
            {
                model.UserAccounts = await _accountService.GetUserAccountsAsync(userId);
                return View(model);
            }

            var (success, message) = await _txService.TransferAsync(
                userId, model.FromAccountId, model.ToAccountNumber, model.Amount, model.Pin);

            if (success)
            {
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _audit.LogAsync(userId,
                    $"Transfer of {model.Amount:N2} from account #{model.FromAccountId} to {model.ToAccountNumber}.", ip);

                TempData["Success"] = message;
                return RedirectToAction("Journal");
            }

            TempData["Error"] = message;
            model.UserAccounts = await _accountService.GetUserAccountsAsync(userId);
            return View(model);
        }

        // GET /transaction/journal
        [HttpGet]
        public async Task<IActionResult> Journal(int page = 1)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var entries = await _txService.GetJournalAsync(userId, page);
            ViewBag.Page = page;
            return View(entries);
        }

        // GET /transaction/setpin
        [HttpGet]
        public IActionResult SetPin() => View();

        // POST /transaction/setpin
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> SetPin(string pin, string confirmPin)
        {
            if (pin != confirmPin || !System.Text.RegularExpressions.Regex.IsMatch(pin, @"^\d{4}$"))
            {
                TempData["Error"] = "PINs do not match or PIN is not 4 digits.";
                return View();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            await _txService.SetPinAsync(userId, pin);

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _audit.LogAsync(userId, "User changed their transaction PIN.", ip);

            TempData["Success"] = "Transaction PIN updated successfully.";
            return RedirectToAction("Index", "Dashboard");
        }
    }
}
