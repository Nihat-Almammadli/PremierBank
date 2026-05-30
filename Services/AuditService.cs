using PremierBank.Data;
using PremierBank.Models;
using PremierBank.Services.Interfaces;

namespace PremierBank.Services
{
    public class AuditService : IAuditService
    {
        private readonly AppDbContext _db;

        public AuditService(AppDbContext db)
        {
            _db = db;
        }

        /// <summary>Writes an immutable audit entry to the database.</summary>
        public async Task LogAsync(int userId, string action, string? ipAddress = null)
        {
            var log = new AuditLog
            {
                UserId = userId,
                ActionTaken = action,
                IPAddress = ipAddress ?? "Unknown",
                Timestamp = DateTime.UtcNow
            };
            _db.AuditLogs.Add(log);
            await _db.SaveChangesAsync();
        }
    }
}
