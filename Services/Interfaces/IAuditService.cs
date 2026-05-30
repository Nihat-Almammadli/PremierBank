namespace PremierBank.Services.Interfaces
{
    public interface IAuditService
    {
        Task LogAsync(int userId, string action, string? ipAddress = null);
    }
}
