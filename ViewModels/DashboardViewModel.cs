using PremierBank.Models;

namespace PremierBank.ViewModels.Dashboard
{
    public class DashboardViewModel
    {
        public string Username { get; set; } = string.Empty;
        public decimal TotalBalanceAzn { get; set; }   // Aggregated base currency display
        public decimal BalanceAzn { get; set; }
        public decimal BalanceUsd { get; set; }
        public decimal BalanceEur { get; set; }
        public List<Account> Accounts { get; set; } = new();
        public List<PremierBank.Models.Transaction> RecentTransactions { get; set; } = new();
    }
}
