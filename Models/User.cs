using System.ComponentModel.DataAnnotations;

namespace PremierBank.Models
{
    /// <summary>
    /// Represents a bank client or administrator.
    /// PasswordHash: BCrypt salted hash (never plaintext).
    /// TransactionPin: AES-encrypted via IDataProtector.
    /// IsActive: false = account frozen by Admin.
    /// </summary>
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Username { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>Encrypted 4-digit PIN used to authorise transfers.</summary>
        public string? TransactionPin { get; set; }

        [Required]
        public string Role { get; set; } = "User"; // "User" or "Admin"

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Account> Accounts { get; set; } = new List<Account>();
        public ICollection<Loan> Loans { get; set; } = new List<Loan>();
        public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
        public ICollection<SupportTicket> SupportTickets { get; set; } = new List<SupportTicket>();
    }
}
