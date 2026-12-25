using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Notifications.Application.Interfaces;
using RozetkaClone.Modules.Notifications.Infrastructure.Persistence;
using RozetkaClone.Modules.Notifications.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Notifications.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<NotificationsDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", NotificationsDbContext.Schema)));

        services.AddScoped<INotificationRepository, NotificationRepository>();
        return services;
    }
}