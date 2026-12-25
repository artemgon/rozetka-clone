using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Promotions.Application.Services;

namespace RozetkaClone.Modules.Promotions.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPromotionsApplication(this IServiceCollection services)
    {
        services.AddScoped<IPromotionService, PromotionService>();
        return services;
    }
}