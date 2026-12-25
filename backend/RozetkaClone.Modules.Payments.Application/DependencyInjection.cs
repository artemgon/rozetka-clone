using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Payments.Application.Services;

namespace RozetkaClone.Modules.Payments.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentsApplication(this IServiceCollection services)
    {
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }
}   