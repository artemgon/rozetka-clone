using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Favorites.Application.Abstractions;
using RozetkaClone.Modules.Favorites.Infrastructure.Persistence;
using RozetkaClone.Modules.Favorites.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Favorites.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFavoritesInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<FavoritesDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", FavoritesDbContext.Schema)));

        services.AddScoped<IFavoriteRepository, FavoriteRepository>();
        return services;
    }
}