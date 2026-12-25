using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RozetkaClone.Modules.Delivery.Domain.Entities;

namespace RozetkaClone.Modules.Delivery.Infrastructure.Persistence.Configurations;

public class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
{
    public void Configure(EntityTypeBuilder<Shipment> builder)
    {
        builder.ToTable("shipments");
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).ValueGeneratedNever();

        builder.HasIndex(s => s.OrderId);
        builder.HasIndex(s => s.UserId);
        builder.HasIndex(s => s.TrackingNumber).IsUnique();

        builder.Property(s => s.Provider).HasConversion<string>().HasMaxLength(30);
        builder.Property(s => s.Status).HasConversion<string>().HasMaxLength(30);
        builder.Property(s => s.TrackingNumber).IsRequired().HasMaxLength(100);
        builder.Property(s => s.RecipientName).IsRequired().HasMaxLength(150);
        builder.Property(s => s.RecipientPhone).IsRequired().HasMaxLength(30);
        builder.Property(s => s.City).IsRequired().HasMaxLength(100);
        builder.Property(s => s.AddressOrBranch).IsRequired().HasMaxLength(300);
        builder.Property(s => s.ShippingCost).HasPrecision(18, 2);
    }
}