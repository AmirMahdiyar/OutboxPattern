using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OutboxPattern.Domain.Entities;

namespace OutboxPattern.Database.Configuration
{
    public class AccountSnapShotConfiguration : IEntityTypeConfiguration<AccountSnapShot>
    {
        public void Configure(EntityTypeBuilder<AccountSnapShot> builder)
        {
            builder.ToTable("AccountSnapShots");

            builder.Property<int>("Id").ValueGeneratedOnAdd();
            builder.HasKey("Id");

            builder.Property("_name")
                .HasColumnName("Name")
                .IsRequired();

            builder.Property("_lastName")
                .HasColumnName("LastName")
                .IsRequired();

            builder.Property("_phoneNumber")
                .HasColumnName("PhoneNumber")
                .IsRequired();

            builder.Property("_dateOfSnapShot")
                .HasColumnName("DateOfSnapShot")
                .IsRequired();
        }
    }
}
