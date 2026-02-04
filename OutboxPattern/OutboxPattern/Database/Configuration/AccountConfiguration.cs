using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Database.Configuration
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder
                .HasKey(x => x.Id);

            builder
                .Property(x => x.Id)
                .IsRequired()
                .ValueGeneratedNever();

            builder
                .Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(40);

            builder
                .Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(40);

            builder
                .Property(x => x.PhoneNumber)
                .IsRequired()
                .HasMaxLength(40);

            builder.HasOne(a => a.Wallet)
                           .WithOne()
                           .HasForeignKey<Wallet>(w => w.AccountId)
                           .OnDelete(DeleteBehavior.Cascade);

            builder.Ignore(a => a.DomainEvents);
        }
    }
}
