using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Delivery.Application.Services;

namespace RozetkaClone.Modules.Delivery.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddDeliveryApplication(this IServiceCollection services)
    {
        services.AddScoped<IDeliveryService, DeliveryService>();
        return services;
    }
}