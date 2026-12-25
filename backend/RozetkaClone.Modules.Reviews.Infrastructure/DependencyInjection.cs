using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Reviews.Application.Interfaces;
using RozetkaClone.Modules.Reviews.Infrastructure.Persistence;
using RozetkaClone.Modules.Reviews.Infrastructure.Persistence.Repositories;

namespace RozetkaClone.Modules.Reviews.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddReviewsInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Database");

        services.AddDbContext<ReviewsDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", ReviewsDbContext.Schema)));

        services.AddScoped<IReviewRepository, ReviewRepository>();
        return services;
    }
}