using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Orders.Application.Interfaces;
using RozetkaClone.Modules.Orders.Infrastructure.Persistence;
using RozetkaClone.Modules.Orders.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Orders.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<OrdersDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", OrdersDbContext.Schema)));

        services.AddScoped<IOrderRepository, OrderRepository>();
        return services;
    }
}