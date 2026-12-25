using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Delivery.Application.Interfaces;
using RozetkaClone.Modules.Delivery.Infrastructure.Persistence;
using RozetkaClone.Modules.Delivery.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Delivery.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddDeliveryInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<DeliveryDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", DeliveryDbContext.Schema)));

        services.AddScoped<IShipmentRepository, ShipmentRepository>();
        return services;
    }
}