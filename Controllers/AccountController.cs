using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using PremierBank.Services;

namespace PremierBank.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly AccountService _accountService;

        public AccountController(AccountService accountService)
        {
            _accountService = accountService;
        }

        // GET /account and GET /account/index
        [HttpGet("account")]
        [HttpGet("account/index")]
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var accounts = await _accountService.GetUserAccountsAsync(userId);
            return View(accounts);
        }

        // GET /account/{slug}
        [HttpGet("account/{slug}")]
        public async Task<IActionResult> Detail(string slug)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var account = await _accountService.GetBySlugAsync(slug, userId);

            if (account == null)
                return NotFound();

            return View(account);
        }
    }
}
