using System.ComponentModel.DataAnnotations;

namespace PremierBank.Models
{
    /// <summary>
    /// Secure message / support ticket from a User to Admin.
    /// Status: Open | InProgress | Closed
    /// </summary>
    public class SupportTicket
    {
        public int SupportTicketId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required, MaxLength(2000)]
        public string Message { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? AdminReply { get; set; }

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Open"; // Open | InProgress | Closed

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? RepliedAt { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
