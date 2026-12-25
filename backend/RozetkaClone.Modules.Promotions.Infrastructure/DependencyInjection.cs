using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Promotions.Application.Interfaces;
using RozetkaClone.Modules.Promotions.Infrastructure.Persistence;
using RozetkaClone.Modules.Promotions.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Promotions.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPromotionsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<PromotionsDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", PromotionsDbContext.Schema)));

        services.AddScoped<IPromotionRepository, PromotionRepository>();
        services.AddScoped<IPromoCodeRepository, PromoCodeRepository>();
        return services;
    }
}