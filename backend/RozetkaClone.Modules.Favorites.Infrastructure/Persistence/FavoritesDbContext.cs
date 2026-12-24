using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Favorites.Domain.Entities;

namespace RozetkaClone.Modules.Favorites.Infrastructure.Persistence;

public class FavoritesDbContext(DbContextOptions<FavoritesDbContext> options) : DbContext(options)
{
    public const string Schema = "favorites";

    public DbSet<FavoriteList> FavoriteLists => Set<FavoriteList>();
    public DbSet<FavoriteItem> FavoriteItems => Set<FavoriteItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(FavoritesDbContext).Assembly);
    }
}