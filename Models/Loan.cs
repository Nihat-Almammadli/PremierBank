using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PremierBank.Models
{
    /// <summary>
    /// Loan application submitted by a User.
    /// Status lifecycle: Pending → Approved | Rejected
    /// InterestRate: stored as percentage (e.g., 12.5 = 12.5%)
    /// </summary>
    public class Loan
    {
        public int LoanId { get; set; }

        public int UserId { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [Column(TypeName = "decimal(5,2)")]
        public decimal InterestRate { get; set; } = 12.00m;

        public int TermMonths { get; set; } = 12;

        [Required, MaxLength(20)]
        public string Status { get; set; } = "Pending"; // Pending | Approved | Rejected

        [MaxLength(1000)]
        public string? Purpose { get; set; }

        [MaxLength(500)]
        public string? AdminNote { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.UtcNow;

        public DateTime? ReviewedDate { get; set; }

        // Navigation
        public User User { get; set; } = null!;
    }
}
