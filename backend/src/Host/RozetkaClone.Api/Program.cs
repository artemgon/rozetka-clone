using RozetkaClone.Modules.Catalog.Application;
using RozetkaClone.Modules.Catalog.Infrastructure;
using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Catalog.Infrastructure.Persistence;
using RozetkaClone.Modules.Identity.Infrastructure;
using RozetkaClone.Modules.Identity.Application;
using RozetkaClone.Modules.Identity.Infrastructure.Seeder;
using RozetkaClone.Api.Middleware;
using RozetkaClone.Modules.Cart.Infrastructure;
using RozetkaClone.Modules.Favorites.Infrastructure;
using RozetkaClone.Modules.Favorites.Application;
using RozetkaClone.Modules.Orders.Infrastructure;
using RozetkaClone.Modules.Orders.Application;
using RozetkaClone.Modules.Payments.Infrastructure;
using RozetkaClone.Modules.Payments.Application;
using RozetkaClone.Modules.Reviews.Infrastructure;
using RozetkaClone.Modules.Reviews.Application;
using RozetkaClone.Modules.Promotions.Infrastructure;
using RozetkaClone.Modules.Promotions.Application;
using RozetkaClone.Modules.Delivery.Infrastructure;
using RozetkaClone.Modules.Delivery.Application;
using RozetkaClone.Modules.Notifications.Infrastructure;
using RozetkaClone.Modules.Notifications.Application;

var builder = WebApplication.CreateBuilder(args);

// Add Catalog module services

builder.Services.AddCatalogApplication();
builder.Services.AddCatalogInfrastructure();

builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Database")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddIdentityApplication();
builder.Services.AddIdentityInfrastructure(builder.Configuration);
builder.Services.AddCartInfrastructure(builder.Configuration);
builder.Services.AddFavoritesApplication();
builder.Services.AddFavoritesInfrastructure(builder.Configuration);
builder.Services.AddOrdersApplication();
builder.Services.AddOrdersInfrastructure(builder.Configuration);
builder.Services.AddPaymentsApplication();
builder.Services.AddPaymentsInfrastructure(builder.Configuration);
builder.Services.AddReviewsApplication();
builder.Services.AddReviewsInfrastructure(builder.Configuration);
builder.Services.AddPromotionsApplication();
builder.Services.AddPromotionsInfrastructure(builder.Configuration);
builder.Services.AddDeliveryApplication();
builder.Services.AddDeliveryInfrastructure(builder.Configuration);
builder.Services.AddNotificationsApplication();
builder.Services.AddNotificationsInfrastructure(builder.Configuration);

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendCors", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:5173",
                "https://localhost:5173"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

var app = builder.Build();

app.UseStaticFiles();

using (var scope = app.Services.CreateScope())
{
    var catalogDb = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    await CatalogSeeder.SeedAsync(catalogDb);
}

app.UseMiddleware<ExceptionMiddleware>();

await IdentitySeeder.SeedAsync(app.Services);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}


app.UseHttpsRedirection();
app.UseCors("FrontendCors");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
