using Microsoft.EntityFrameworkCore;
using PremierBank.Data;
using PremierBank.Models;

namespace PremierBank.Services
{
    public class AccountService
    {
        private readonly AppDbContext _db;

        public AccountService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<List<Account>> GetUserAccountsAsync(int userId)
        {
            return await _db.Accounts
                .Where(a => a.UserId == userId)
                .OrderBy(a => a.CurrencyType)
                .ToListAsync();
        }

        public async Task<Account?> GetBySlugAsync(string slug, int userId)
        {
            return await _db.Accounts
                .Include(a => a.Transactions.OrderByDescending(t => t.Timestamp).Take(20))
                .FirstOrDefaultAsync(a => a.Slug == slug && a.UserId == userId);
        }

        public async Task<Account?> GetByNumberAsync(string accountNumber)
        {
            return await _db.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == accountNumber);
        }

        /// <summary>
        /// Generates a unique 12-digit account number and a URL-safe slug.
        /// </summary>
        public async Task<Account> CreateAccountAsync(int userId, string currency, string type)
        {
            var number = await GenerateUniqueAccountNumberAsync();
            var user = await _db.Users.FindAsync(userId);
            var slug = GenerateSlug(user!.Username, currency, type, number[^4..]);

            var account = new Account
            {
                UserId = userId,
                AccountNumber = number,
                Balance = 0,
                AccountType = type,
                CurrencyType = currency,
                Slug = slug
            };
            _db.Accounts.Add(account);
            await _db.SaveChangesAsync();
            return account;
        }

        private async Task<string> GenerateUniqueAccountNumberAsync()
        {
            string number;
            do
            {
                number = new Random().NextInt64(100000000000L, 999999999999L).ToString();
            } while (await _db.Accounts.AnyAsync(a => a.AccountNumber == number));
            return number;
        }

        private static string GenerateSlug(string username, string currency, string type, string suffix)
        {
            var raw = $"{username}-{currency}-{type}-{suffix}".ToLower();
            return System.Text.RegularExpressions.Regex.Replace(raw, @"[^a-z0-9\-]", "-");
        }
    }
}
