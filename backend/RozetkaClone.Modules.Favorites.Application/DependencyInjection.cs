using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Extensions.DependencyInjection;
using RozetkaClone.Modules.Favorites.Application.Services;

namespace RozetkaClone.Modules.Favorites.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddFavoritesApplication(this IServiceCollection services)
    {
        services.AddScoped<IFavoriteService, FavoriteService>();
        return services;
    }
}
