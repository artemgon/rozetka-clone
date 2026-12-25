using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Notifications.Application.Services;

namespace RozetkaClone.Modules.Notifications.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationsApplication(this IServiceCollection services)
    {
        services.AddScoped<INotificationService, NotificationService>();
        return services;
    }
}