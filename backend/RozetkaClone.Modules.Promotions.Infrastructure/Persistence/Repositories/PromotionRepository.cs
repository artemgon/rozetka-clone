using Microsoft.EntityFrameworkCore;
using RozetkaClone.Modules.Promotions.Application.Interfaces;
using RozetkaClone.Modules.Promotions.Domain.Entities;
using RozetkaClone.Modules.Promotions.Domain.Enums;

namespace RozetkaClone.Modules.Promotions.Infrastructure.Persistence.Repositories;

public class PromotionRepository(PromotionsDbContext dbContext) : IPromotionRepository
{
    public Task<Promotion?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        dbContext.Promotions.FirstOrDefaultAsync(p => p.Id == id, ct);

    public Task<List<Promotion>> GetAllAsync(PromotionStatus? status = null, CancellationToken ct = default)
    {
        var query = dbContext.Promotions.AsQueryable();
        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        return query.OrderByDescending(p => p.CreatedAtUtc).ToListAsync(ct);
    }

    public Task AddAsync(Promotion promotion, CancellationToken ct = default) =>
        dbContext.Promotions.AddAsync(promotion, ct).AsTask();

    public void Delete(Promotion promotion) =>
        dbContext.Promotions.Remove(promotion);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        dbContext.SaveChangesAsync(ct);
}