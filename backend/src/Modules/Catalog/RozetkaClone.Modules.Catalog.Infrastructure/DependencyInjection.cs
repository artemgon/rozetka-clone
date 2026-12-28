using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Catalog.Application.Interfaces;
using RozetkaClone.Modules.Catalog.Infrastructure.Persistence.Repositories;
using RozetkaClone.Modules.Catalog.Infrastructure.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace RozetkaClone.Modules.Catalog.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddCatalogInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IImageStorage, LocalImageStorage>();
        return services;
    }
}