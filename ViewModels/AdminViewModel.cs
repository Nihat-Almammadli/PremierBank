using PremierBank.Models;

namespace PremierBank.ViewModels.Admin
{
    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int FrozenUsers { get; set; }
        public int PendingLoans { get; set; }
        public int OpenTickets { get; set; }
        public decimal TotalDeposits { get; set; }
        public List<AuditLog> RecentLogs { get; set; } = new();
    }

    public class AdminUsersViewModel
    {
        public List<User> Users { get; set; } = new();
    }

    public class AdminLoansViewModel
    {
        public List<Models.Loan> PendingLoans { get; set; } = new();
        public List<Models.Loan> ReviewedLoans { get; set; } = new();
    }

    public class LoanReviewViewModel
    {
        public int LoanId { get; set; }
        public string Action { get; set; } = string.Empty; // "Approve" or "Reject"
        public string? AdminNote { get; set; }
    }
}
