using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RozetkaClone.Modules.Payments.Domain.Entities;

namespace RozetkaClone.Modules.Payments.Infrastructure.Persistence.Configurations;

public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
{
    public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
    {
        builder.ToTable("payment_transactions");
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).ValueGeneratedNever();

        builder.Property(t => t.ExternalTransactionId).IsRequired().HasMaxLength(150);
        builder.Property(t => t.Message).IsRequired().HasMaxLength(500);
        builder.Property(t => t.Amount).HasPrecision(18, 2);
    }
}