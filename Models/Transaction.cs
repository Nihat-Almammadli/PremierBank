using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PremierBank.Models
{
    /// <summary>
    /// Records every financial movement.
    /// Type: Deposit | Withdrawal | Transfer
    /// Status: Completed | Pending | Failed
    /// RecipientAccountNumber: populated for Transfer type.
    /// </summary>
    public class Transaction
    {
        public int TransactionId { get; set; }

        public int AccountId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Required, MaxLength(20)]
        public string Type { get; set; } = "Deposit"; // Deposit | Withdrawal | Transfer

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Completed"; // Completed | Pending | Failed

        [MaxLength(500)]
        public string? Description { get; set; }

        [MaxLength(20)]
        public string? RecipientAccountNumber { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Navigation
        public Account Account { get; set; } = null!;
    }
}
