using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Promotions.Domain.Entities;

namespace RozetkaClone.Modules.Promotions.Infrastructure.Persistence;

public class PromotionsDbContext(DbContextOptions<PromotionsDbContext> options) : DbContext(options)
{
    public const string Schema = "promotions";

    public DbSet<Promotion> Promotions => Set<Promotion>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PromotionsDbContext).Assembly);
    }
}