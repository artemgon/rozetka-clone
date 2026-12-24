using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RozetkaClone.Modules.Favorites.Domain.Entities;

namespace RozetkaClone.Modules.Favorites.Infrastructure.Persistence.Configurations;

public class FavoriteListConfiguration : IEntityTypeConfiguration<FavoriteList>
{
    public void Configure(EntityTypeBuilder<FavoriteList> builder)
    {
        builder.ToTable("favorite_lists");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.Id).ValueGeneratedNever();

        builder.Property(l => l.Name).IsRequired().HasMaxLength(150);
        builder.HasIndex(l => l.UserId);

        builder.HasMany(l => l.Items)
            .WithOne(i => i.FavoriteList)
            .HasForeignKey(i => i.FavoriteListId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}