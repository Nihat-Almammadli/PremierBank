using Microsoft.EntityFrameworkCore;
using PremierBank.Models;

namespace PremierBank.Data
{
    /// <summary>
    /// Central EF Core DbContext.
    /// Fluent API configures indexes, unique constraints, and cascade rules.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Transaction> Transactions => Set<Transaction>();
        public DbSet<Loan> Loans => Set<Loan>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
        public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Users ────────────────────────────────────────────────────────────
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Username).IsUnique();
                entity.Property(u => u.Role).HasDefaultValue("User");
                entity.Property(u => u.IsActive).HasDefaultValue(true);
            });

            // ── Accounts ─────────────────────────────────────────────────────────
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasIndex(a => a.AccountNumber).IsUnique();
                entity.HasIndex(a => a.Slug).IsUnique();

                entity.HasOne(a => a.User)
                      .WithMany(u => u.Accounts)
                      .HasForeignKey(a => a.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Transactions ──────────────────────────────────────────────────────
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasOne(t => t.Account)
                      .WithMany(a => a.Transactions)
                      .HasForeignKey(t => t.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Loans ─────────────────────────────────────────────────────────────
            modelBuilder.Entity<Loan>(entity =>
            {
                entity.HasOne(l => l.User)
                      .WithMany(u => u.Loans)
                      .HasForeignKey(l => l.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── AuditLogs ─────────────────────────────────────────────────────────
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasOne(al => al.User)
                      .WithMany(u => u.AuditLogs)
                      .HasForeignKey(al => al.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // ── SupportTickets ────────────────────────────────────────────────────
            modelBuilder.Entity<SupportTicket>(entity =>
            {
                entity.HasOne(st => st.User)
                      .WithMany(u => u.SupportTickets)
                      .HasForeignKey(st => st.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
