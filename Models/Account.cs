using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PremierBank.Models
{
    /// <summary>
    /// A bank account belonging to a User.
    /// AccountNumber: auto-generated 12-digit number.
    /// Slug: URL-friendly identifier (e.g., "john-azn-primary").
    /// CurrencyType: AZN | USD | EUR
    /// </summary>
    public class Account
    {
        public int AccountId { get; set; }

        public int UserId { get; set; }

        [Required, MaxLength(20)]
        public string AccountNumber { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; } = 0;

        [Required, MaxLength(50)]
        public string AccountType { get; set; } = "Checking"; // Checking | Savings

        [Required, MaxLength(200)]
        public string Slug { get; set; } = string.Empty;

        [Required, MaxLength(3)]
        public string CurrencyType { get; set; } = "AZN"; // AZN | USD | EUR

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public User User { get; set; } = null!;
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
