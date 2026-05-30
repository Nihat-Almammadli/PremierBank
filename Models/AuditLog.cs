using System.ComponentModel.DataAnnotations;

namespace PremierBank.Models
{
    /// <summary>
    /// Immutable audit trail entry.
    /// Written by AuditService on every sensitive operation.
    /// IPAddress: captured from HttpContext.Connection.RemoteIpAddress.
    /// </summary>
    public class AuditLog
    {
        [Key]
        public int LogId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(500)]
        public string ActionTaken { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? IPAddress { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Navigation
        public User User { get; set; } = null!;
    }
}
