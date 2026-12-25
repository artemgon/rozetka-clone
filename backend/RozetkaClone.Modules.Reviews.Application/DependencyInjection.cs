using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Reviews.Application.Services;

namespace RozetkaClone.Modules.Reviews.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddReviewsApplication(this IServiceCollection services)
    {
        services.AddScoped<IReviewService, ReviewService>();
        return services;
    }
}