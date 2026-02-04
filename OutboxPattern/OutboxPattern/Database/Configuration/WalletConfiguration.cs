using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Database.Configuration
{
    public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
    {
        public void Configure(EntityTypeBuilder<Wallet> builder)
        {
            builder.ToTable("Wallets");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.Amount)
                   .HasColumnType("decimal(18,2)")
                   .HasDefaultValue(0);

            builder.Ignore(w => w.DomainEvents);
        }
    }
}
