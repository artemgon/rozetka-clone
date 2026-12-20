using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Cart.Application.Interfaces;
using RozetkaClone.Modules.Cart.Infrastructure.Persistence;
using RozetkaClone.Modules.Cart.Infrastructure.Persistence.Repositories;
using RozetkaClone.Modules.Cart.Infrastructure.Services;

namespace RozetkaClone.Modules.Cart.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCartInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<CartDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "cart")));

        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<ICartService, CartService>();

        return services;
    }
}