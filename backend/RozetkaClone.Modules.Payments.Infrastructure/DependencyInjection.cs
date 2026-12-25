using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Payments.Application.Interfaces;
using RozetkaClone.Modules.Payments.Infrastructure.Persistence;
using RozetkaClone.Modules.Payments.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Payments.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPaymentsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<PaymentsDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", PaymentsDbContext.Schema)));

        services.AddScoped<IPaymentRepository, PaymentRepository>();
        return services;
    }
}