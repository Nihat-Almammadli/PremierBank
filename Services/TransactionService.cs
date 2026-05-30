using Microsoft.EntityFrameworkCore;
using PremierBank.Data;
using PremierBank.Models;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.Extensions.Logging;

namespace PremierBank.Services
{
    public class TransactionService
    {
        private readonly AppDbContext _db;
        private readonly IDataProtector _protector;
        private readonly ILogger<TransactionService> _logger;

        public TransactionService(AppDbContext db, IDataProtectionProvider dp, ILogger<TransactionService> logger)
        {
            _db = db;
            // Purpose string ties the protector to PIN usage only
            _protector = dp.CreateProtector("PremierBank.TransactionPin.v1");
            _logger = logger;
        }

        /// <summary>
        /// Executes a transfer after verifying the user's encrypted PIN.
        /// Both debit and credit operations are wrapped in a DB transaction
        /// to guarantee atomicity.
        /// </summary>
        public async Task<(bool Success, string Message)> TransferAsync(
            int userId, int fromAccountId, string toAccountNumber,
            decimal amount, string pinInput)
        {
            // 1. Verify PIN
            var user = await _db.Users.FindAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.TransactionPin))
                return (false, "Transaction PIN not configured. Please set your PIN in settings.");

            string decryptedPin;
            try { decryptedPin = _protector.Unprotect(user.TransactionPin); }
            catch { return (false, "PIN verification failed. Please contact support."); }

            if (decryptedPin != pinInput)
                return (false, "Incorrect PIN. Please try again.");

            // 2. Validate source account ownership
            var fromAccount = await _db.Accounts
                .FirstOrDefaultAsync(a => a.AccountId == fromAccountId && a.UserId == userId);
            if (fromAccount == null)
                return (false, "Source account not found.");

            if (fromAccount.Balance < amount)
                return (false, "Insufficient funds.");

            // 3. Validate destination
            var toAccount = await _db.Accounts
                .FirstOrDefaultAsync(a => a.AccountNumber == toAccountNumber);
            if (toAccount == null)
                return (false, "Recipient account not found.");

            if (toAccount.AccountId == fromAccountId)
                return (false, "Cannot transfer to the same account.");

            // Prevent near-duplicate transfers (same from, to, amount within last 30 seconds)
            var duplicateCutoff = DateTime.UtcNow.AddSeconds(-30);
            var isDuplicate = await _db.Transactions.AnyAsync(t =>
                t.AccountId == fromAccountId &&
                t.RecipientAccountNumber == toAccountNumber &&
                t.Type == "Transfer" &&
                t.Amount == amount &&
                t.Timestamp >= duplicateCutoff);

            if (isDuplicate)
            {
                _logger.LogWarning("TransferAsync: duplicate transfer blocked. userId={UserId}, from={FromId}, to={To}, amount={Amount}",
                    userId, fromAccountId, toAccountNumber, amount);
                return (false, "Possible duplicate transfer detected. Please wait a moment and check your transactions.");
            }

            // 4. Execute atomically
            await using var dbTx = await _db.Database.BeginTransactionAsync();
            try
            {
                fromAccount.Balance -= amount;
                toAccount.Balance += amount;

                _db.Transactions.Add(new Transaction
                {
                    AccountId = fromAccount.AccountId,
                    Amount = amount,
                    Type = "Transfer",
                    Status = "Completed",
                    Description = $"Transfer to {toAccountNumber}",
                    RecipientAccountNumber = toAccountNumber,
                    Timestamp = DateTime.UtcNow
                });

                _db.Transactions.Add(new Transaction
                {
                    AccountId = toAccount.AccountId,
                    Amount = amount,
                    Type = "Deposit",
                    Status = "Completed",
                    Description = $"Transfer received from {fromAccount.AccountNumber}",
                    Timestamp = DateTime.UtcNow
                });

                await _db.SaveChangesAsync();
                await dbTx.CommitAsync();
                return (true, $"Transfer of {amount:N2} {fromAccount.CurrencyType} completed successfully.");
            }
            catch
            {
                await dbTx.RollbackAsync();
                return (false, "Transfer failed due to a system error. Please try again.");
            }
        }

        public async Task<bool> SetPinAsync(int userId, string newPin)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return false;
            user.TransactionPin = _protector.Protect(newPin);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<List<Transaction>> GetJournalAsync(int userId, int page = 1, int pageSize = 20)
        {
            var accountIds = await _db.Accounts
                .Where(a => a.UserId == userId)
                .Select(a => a.AccountId)
                .ToListAsync();

            return await _db.Transactions
                .Where(t => accountIds.Contains(t.AccountId))
                .Include(t => t.Account)
                .OrderByDescending(t => t.Timestamp)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
    }
}
