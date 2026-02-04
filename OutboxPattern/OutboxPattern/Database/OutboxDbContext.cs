using Microsoft.EntityFrameworkCore;
using OutboxPattern.Database.Configuration;
using OutboxPattern.Database.Outbox;
using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Database
{
    public class OutboxDbContext : DbContext
    {
        public OutboxDbContext(DbContextOptions<OutboxDbContext> options) : base(options)
        {
        }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Wallet> Wallets { get; set; }
        public DbSet<AccountSnapShot> AccountSnapShots { get; set; }
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AccountConfiguration).Assembly);

        }
    }
}
