using System.ComponentModel.DataAnnotations;
using PremierBank.Models;

namespace PremierBank.ViewModels.Transaction
{
    public class TransferViewModel
    {
        [Required(ErrorMessage = "Please select a source account")]
        public int FromAccountId { get; set; }

        [Required(ErrorMessage = "Recipient account number is required")]
        [RegularExpression(@"^\d{12}$", ErrorMessage = "Account number must be exactly 12 digits")]
        public string ToAccountNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Amount is required")]
        [Range(0.01, 9999999.99, ErrorMessage = "Amount must be greater than zero")]
        public decimal Amount { get; set; }

        [MaxLength(300)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Transaction PIN is required")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "PIN must be 4 digits")]
        public string Pin { get; set; } = string.Empty;

        // Populated in GET for dropdown
        public List<Account> UserAccounts { get; set; } = new();
    }
}
