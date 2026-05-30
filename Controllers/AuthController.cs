using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using PremierBank.Data;
using PremierBank.Models;
using PremierBank.Services;
using PremierBank.Services.Interfaces;
using PremierBank.ViewModels.Auth;
using Microsoft.AspNetCore.DataProtection;

namespace PremierBank.Controllers
{
    public class AuthController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IAuditService _audit;
        private readonly TransactionService _txService;

        public AuthController(AppDbContext db, IAuditService audit, TransactionService txService)
        {
            _db = db;
            _audit = audit;
            _txService = txService;
        }

        // GET /auth/login
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");

            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // POST /auth/login
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == model.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError("", "Invalid username or password.");
                return View(model);
            }

            if (!user.IsActive)
            {
                ModelState.AddModelError("", "Your account has been suspended. Please contact support.");
                return View(model);
            }

            // Build claims principal
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username),
                new(ClaimTypes.Role, user.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);

            var props = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                ExpiresUtc = model.RememberMe
                    ? DateTimeOffset.UtcNow.AddDays(14)
                    : DateTimeOffset.UtcNow.AddMinutes(30)
            };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, props);

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _audit.LogAsync(user.Id, $"User '{user.Username}' logged in.", ip);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        // GET /auth/register
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Dashboard");
            return View();
        }

        // POST /auth/register
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _db.Users.AnyAsync(u => u.Username == model.Username))
            {
                ModelState.AddModelError("Username", "That username is already taken.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password, workFactor: 12),
                Role = "User",
                IsActive = true
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // Set PIN using the service (encrypts it)
            await _txService.SetPinAsync(user.Id, model.TransactionPin);

            // Auto-create one AZN checking account
            var accountService = HttpContext.RequestServices.GetRequiredService<AccountService>();
            await accountService.CreateAccountAsync(user.Id, "AZN", "Checking");

            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
            await _audit.LogAsync(user.Id, $"New user '{user.Username}' registered.", ip);

            TempData["Success"] = "Account created successfully. Please log in.";
            return RedirectToAction("Login");
        }

        // POST /auth/logout
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString();
                await _audit.LogAsync(userId, $"User '{User.Identity.Name}' logged out.", ip);
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
