using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Orders.Application.Services;

namespace RozetkaClone.Modules.Orders.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddOrdersApplication(this IServiceCollection services)
    {
        services.AddScoped<IOrderService, OrderService>();
        return services;
    }
}