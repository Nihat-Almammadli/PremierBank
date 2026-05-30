using PremierBank.Models;
using BCrypt.Net;

namespace PremierBank.Data
{
    /// <summary>
    /// Seeds the database with an Admin account and two demo Users on first run.
    /// Called from Program.cs after EnsureCreated / migration.
    /// </summary>
    public static class DbSeeder
    {
        public static void Seed(AppDbContext db)
        {
            // Only seed if no users exist
            if (db.Users.Any()) return;

            // ── Admin ─────────────────────────────────────────────────────────────
            var admin = new User
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@Premier1", workFactor: 12),
                Role = "Admin",
                IsActive = true,
                TransactionPin = null
            };
            db.Users.Add(admin);

            // ── Demo User 1: John Doe ─────────────────────────────────────────────
            var john = new User
            {
                Username = "john.doe",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@Premier1", workFactor: 12),
                Role = "User",
                IsActive = true
            };
            db.Users.Add(john);

            // ── Demo User 2: Jane Smith ───────────────────────────────────────────
            var jane = new User
            {
                Username = "jane.smith",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("User@Premier1", workFactor: 12),
                Role = "User",
                IsActive = true
            };
            db.Users.Add(jane);

            db.SaveChanges();

            // ── John's Accounts ───────────────────────────────────────────────────
            db.Accounts.AddRange(
                new Account
                {
                    UserId = john.Id,
                    AccountNumber = "100000000001",
                    Balance = 12500.00m,
                    AccountType = "Checking",
                    CurrencyType = "AZN",
                    Slug = "john-doe-azn-checking"
                },
                new Account
                {
                    UserId = john.Id,
                    AccountNumber = "100000000002",
                    Balance = 4800.00m,
                    AccountType = "Savings",
                    CurrencyType = "USD",
                    Slug = "john-doe-usd-savings"
                },
                new Account
                {
                    UserId = john.Id,
                    AccountNumber = "100000000003",
                    Balance = 2200.00m,
                    AccountType = "Savings",
                    CurrencyType = "EUR",
                    Slug = "john-doe-eur-savings"
                }
            );

            // ── Jane's Accounts ───────────────────────────────────────────────────
            db.Accounts.AddRange(
                new Account
                {
                    UserId = jane.Id,
                    AccountNumber = "200000000001",
                    Balance = 9300.00m,
                    AccountType = "Checking",
                    CurrencyType = "AZN",
                    Slug = "jane-smith-azn-checking"
                },
                new Account
                {
                    UserId = jane.Id,
                    AccountNumber = "200000000002",
                    Balance = 3100.00m,
                    AccountType = "Savings",
                    CurrencyType = "USD",
                    Slug = "jane-smith-usd-savings"
                }
            );

            db.SaveChanges();

            // ── Sample Transactions for John ──────────────────────────────────────
            var johnAznAccount = db.Accounts.First(a => a.Slug == "john-doe-azn-checking");
            db.Transactions.AddRange(
                new Transaction
                {
                    AccountId = johnAznAccount.AccountId,
                    Amount = 15000.00m,
                    Type = "Deposit",
                    Status = "Completed",
                    Description = "Initial deposit",
                    Timestamp = DateTime.UtcNow.AddDays(-30)
                },
                new Transaction
                {
                    AccountId = johnAznAccount.AccountId,
                    Amount = 2500.00m,
                    Type = "Withdrawal",
                    Status = "Completed",
                    Description = "ATM withdrawal",
                    Timestamp = DateTime.UtcNow.AddDays(-15)
                }
            );

            db.SaveChanges();
        }
    }
}
