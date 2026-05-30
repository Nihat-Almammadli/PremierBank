using System.ComponentModel.DataAnnotations;
using PremierBank.Models;

namespace PremierBank.ViewModels.Loan
{
    public class LoanApplicationViewModel
    {
        [Required]
        [Range(100, 500000, ErrorMessage = "Loan amount must be between 100 and 500,000")]
        public decimal Amount { get; set; }

        [Required]
        [Range(1, 360, ErrorMessage = "Term must be between 1 and 360 months")]
        public int TermMonths { get; set; } = 12;

        [Required, MaxLength(1000)]
        public string Purpose { get; set; } = string.Empty;
    }

    public class LoanListViewModel
    {
        public List<PremierBank.Models.Loan> ActiveLoans { get; set; } = new();
        public List<PremierBank.Models.Loan> PastLoans { get; set; } = new();
    }
}
