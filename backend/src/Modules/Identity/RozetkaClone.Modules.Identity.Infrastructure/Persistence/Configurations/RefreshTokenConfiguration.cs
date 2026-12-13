using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RozetkaClone.Modules.Identity.Domain.Entities;
using RozetkaClone.Modules.Identity.Infrastructure.Identity;

namespace RozetkaClone.Modules.Identity.Infrastructure.Persistence.Configurations;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Token)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(x => x.ReplacedByToken)
            .HasMaxLength(256);

        builder.HasIndex(x => x.Token)
            .IsUnique();

        builder.Ignore(x => x.IsActive);
        builder.Ignore(x => x.IsExpired);
        builder.Ignore(x => x.IsRevoked);

        builder.HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
